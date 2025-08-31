using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestion_academica.Models
{
    public class Curso
    {
        public int Id { get; set; }   // PK
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Creditos { get; set; }

        // Relación con Profesor
        public int ProfesorId { get; set; }   // FK
        public Profesor Profesor { get; set; }

        // Relación con Matricula
        public ICollection<Matricula> Matriculas { get; set; }
    }
}
