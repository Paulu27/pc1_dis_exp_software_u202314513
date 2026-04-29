using System;

namespace GestionMatriculas.Domain.Models
{
    // INTERFAZ AGREGADA PARA CUMPLIR CON LA RÚBRICA C04 (Mocks)
    public interface IValidadorRetiro 
    {
        bool PuedeRetirarse(DateTime fechaMatricula, DateTime fechaRetiro);
    }

    public class ValidadorRetiro : IValidadorRetiro 
    {
        public bool PuedeRetirarse(DateTime fechaMatricula, DateTime fechaRetiro) 
        {
            TimeSpan diasTranscurridos = fechaRetiro - fechaMatricula;
            return diasTranscurridos.TotalDays <= 7;
        }
    }

    // CLASES ORIGINALES DEL ENUNCIADO
    public class Estudiante {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Codigo { get; set; }
        public string Email { get; set; }
        public string Carrera { get; set; }
        public Estudiante(string nombre, string apellido, string codigo, string email, string carrera) {
            Nombre = nombre; Apellido = apellido; Codigo = codigo; Email = email; Carrera = carrera;
        }
    }

    public class Curso {
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public int Creditos { get; set; }
        public double CostoPorCredito { get; set; }
        public Curso(string nombre, string codigo, int creditos, double costoPorCredito) {
            Nombre = nombre; Codigo = codigo; Creditos = creditos; CostoPorCredito = costoPorCredito;
        }
    }

    public class PeriodoAcademico {
        public string Nombre { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public PeriodoAcademico(string nombre, DateTime fechaInicio, DateTime fechaFin) {
            Nombre = nombre; FechaInicio = fechaInicio; FechaFin = fechaFin;
        }
    }

    public class Matricula {
        public Estudiante Estudiante { get; set; }
        public Curso Curso { get; set; }
        public PeriodoAcademico Periodo { get; set; }
        public DateTime FechaMatricula { get; set; }
        public string Estado { get; set; } 
        public DateTime FechaRetiro { get; set; }
        public double CostoTotal { get; set; }
        public double MontoDevolucion { get; set; } // Propiedad agregada para poder hacer los Asserts

        private readonly IValidadorRetiro _validadorRetiro;

        public Matricula(Estudiante estudiante, Curso curso, PeriodoAcademico periodo, IValidadorRetiro validadorRetiro) {
            Estudiante = estudiante;
            Curso = curso;
            Periodo = periodo;
            _validadorRetiro = validadorRetiro;
            
            FechaMatricula = DateTime.Now;
            Estado = "Activa"; // Regla 1: Inicia activa
            
            // Regla 2: Multiplicar créditos por costo
            CostoTotal = curso.Creditos * curso.CostoPorCredito; 
            
            // Regla 3: Si tiene 5 créditos o más, descuento del 5%
            if (curso.Creditos >= 5) {
                CostoTotal = CostoTotal * 0.95;
            }
        }

        public void RetirarCurso(DateTime fechaRetiro) {
            // Regla 4: Se evalúa mediante la interfaz inyectada (7 días)
            if (_validadorRetiro.PuedeRetirarse(FechaMatricula, fechaRetiro)) {
                Estado = "Retirada";
                FechaRetiro = fechaRetiro;
                // Regla 5: Se devuelve el 70% del costo total
                MontoDevolucion = CostoTotal * 0.70; 
                Console.WriteLine($"Retiro realizado correctamente. Devolución: S/{MontoDevolucion}");
            } else {
                Console.WriteLine("No se puede retirar el curso. El retiro solo está permitido dentro de los primeros 7 días.");
            }
        }

        public void FinalizarCurso() {
            Estado = "Finalizada";
            Console.WriteLine($"Curso finalizado para el estudiante {Estudiante.Nombre}");
        }
    }
}