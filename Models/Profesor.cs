using System.Collections.Generic;

namespace Gestion_academica.Models
{
    public class Profesor
    {
        public int Id { get; set; }   // PK
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Especialidad { get; set; }
        public string Correo { get; set; }

        // Relación: Un profesor puede impartir varios cursos
        public ICollection<Curso> Cursos { get; set; }
    }
}
