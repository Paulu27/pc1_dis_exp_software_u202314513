using NUnit.Framework;
using System;
using GestionMatriculas.Domain.Models;

namespace GestionMatriculas.Domain.Tests.Matriculas
{
    [TestFixture]
    public class MatriculaIntegrationTests
    {
        // Prueba que simula el todo el proceso de un estudiante: se matricula en un curso con descuento, pero luego intenta retirarse pasados los 7 días
        [Test]
        public void FlujoCompleto_MatriculaYRetiroFueradePlazo_MantieneEstadoActivoYNoDevuelveDinero()
        {
            // Arrange: Instanciamos todas las clases reales (Integración)
            var estudiante = new Estudiante("Ana", "Gomez", "U202111222", "ana@upc.edu.pe", "Sistemas");
            var curso = new Curso("Arquitectura Empresarial", "SI402", 5, 200.0); // Costo: 1000. Descuento 5% = 950
            var periodo = new PeriodoAcademico("2026-1", new DateTime(2026, 3, 1), new DateTime(2026, 7, 15));
            
            // Usamos el validador real
            IValidadorRetiro validadorReal = new ValidadorRetiro();
            
            var matricula = new Matricula(estudiante, curso, periodo, validadorReal);

            // Guardamos la fecha original para sumarle 10 días reales
            DateTime fechaRetiroInvalida = matricula.FechaMatricula.AddDays(10); 

            // Act: Intentamos retirar al alumno pasados los 7 días (10 días después)
            matricula.RetirarCurso(fechaRetiroInvalida);

            // Assert: Verificamos cómo interactuaron todas las reglas de negocio juntas
            Assert.That(matricula.CostoTotal, Is.EqualTo(950.0), "El cálculo inicial debe mantener el 5% de descuento.");
            Assert.That(matricula.Estado, Is.EqualTo("Activa"), "El estado no debe cambiar a 'Retirada' porque pasaron más de 7 días.");
            Assert.That(matricula.MontoDevolucion, Is.EqualTo(0.0), "No debe haber devolución de dinero si el plazo venció.");
        }
    }
}