using System;
using System.Collections.Generic;

namespace Gestion_academica.Models
{
    public class Matricula
    {
        public int Id { get; set; }   // PK

        // Relación con Estudiante
        public int EstudianteId { get; set; }
        public Estudiante Estudiante { get; set; }

        // Relación con Curso
        public int CursoId { get; set; }
        public Curso Curso { get; set; }

        public DateTime FechaMatricula { get; set; }
        public string Estado { get; set; }

        // Relación con Notas
        public ICollection<Nota> Notas { get; set; }
    }
}
