using System;
using System.Collections.Generic;

namespace Gestion_academica.Models
{
    public class Estudiante
    {
        public int Id { get; set; }   // PK
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; }

        // Relación: Un estudiante puede tener muchas matrículas
        public ICollection<Matricula> Matriculas { get; set; }
    }
}
