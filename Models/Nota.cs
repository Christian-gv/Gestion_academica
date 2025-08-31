namespace Gestion_academica.Models
{
    public class Nota
    {
        public int Id { get; set; }   // PK

        // Relación con Matrícula
        public int MatriculaId { get; set; }
        public Matricula Matricula { get; set; }

        public double Parcial1 { get; set; }
        public double Parcial2 { get; set; }
        public double Final { get; set; }
    }
}
