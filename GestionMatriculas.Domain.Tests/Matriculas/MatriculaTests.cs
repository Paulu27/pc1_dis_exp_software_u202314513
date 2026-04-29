using NUnit.Framework;
using Moq;
using System;
using GestionMatriculas.Domain.Models;

namespace GestionMatriculas.Domain.Tests.Matriculas
{
    [TestFixture]
    public class MatriculaTests
    {
        private Mock<IValidadorRetiro> _validadorMock;
        private Estudiante _estudianteMockData;
        private PeriodoAcademico _periodoMockData;

        [SetUp]
        public void Setup()
        {
            // Inicializamos el framework de Mockito/Moq
            _validadorMock = new Mock<IValidadorRetiro>();
            
            _estudianteMockData = new Estudiante("Juan", "Perez", "U202314513", "juan@upc.edu.pe", "Ing. Software");
            _periodoMockData = new PeriodoAcademico("2026-1", new DateTime(2026, 3, 1), new DateTime(2026, 7, 15));
        }

        // Prueba para verificar la regla de negocio fundamental del cálculo
        [Test]
        public void CalcularCosto_CursoMenorA5Creditos_NoAplicaDescuento()
        {
            // Arrange (Regla de negocio: El costo total se calcula multiplicando créditos por costo)
            var curso = new Curso("Base de Datos", "IS201", 4, 100.0); // 4 créditos x 100 = 400

            // Act
            var matricula = new Matricula(_estudianteMockData, curso, _periodoMockData, _validadorMock.Object);

            // Assert
            Assert.That(matricula.CostoTotal, Is.EqualTo(400.0), "Un curso de 4 créditos no debe tener descuento.");
            Assert.That(matricula.Estado, Is.EqualTo("Activa"), "La matrícula debe nacer en estado Activa.");
        }

        // Prueba para verificar si el curso tiene 5 créditos o más para aplicar un descuento del 5%".
        [Test]
        public void CalcularCosto_Curso5CreditosOMas_AplicaDescuento5Porciento()
        {
            // Arrange (Regla de negocio: Si el curso tiene 5 créditos o más, se aplica un descuento del 5%)
            var curso = new Curso("Diseño de Software", "IS301", 5, 100.0); // 5 x 100 = 500. Menos 5% = 475

            // Act
            var matricula = new Matricula(_estudianteMockData, curso, _periodoMockData, _validadorMock.Object);

            // Assert
            Assert.That(matricula.CostoTotal, Is.EqualTo(475.0), "Un curso de 5 créditos debe aplicar el 5% de descuento (500 -> 475).");
        }

        // Prueba para validar la acción de retiro y la devolución del dinero simulando que el estudiante sí está dentro del plazo permitido (<= 7 días)
        [Test]
        public void RetirarCurso_DentroDelPlazoPermitido_CambiaEstadoADevuelto()
        {
            // Arrange
            var curso = new Curso("Programación", "IS101", 3, 100.0); // Costo: 300
            
            // Configuramos el Mock para simular que SÍ estamos dentro de los 7 días
            _validadorMock.Setup(v => v.PuedeRetirarse(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(true);
            
            var matricula = new Matricula(_estudianteMockData, curso, _periodoMockData, _validadorMock.Object);

            // Act
            matricula.RetirarCurso(DateTime.Now.AddDays(2));

            // Assert (Regla de negocio: Si el retiro procede, se devuelve el 70% del costo total)
            Assert.That(matricula.Estado, Is.EqualTo("Retirada"));
            Assert.That(matricula.MontoDevolucion, Is.EqualTo(210.0), "Se debe devolver el 70% de 300 (210).");
            _validadorMock.Verify(v => v.PuedeRetirarse(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
        }
    }
}