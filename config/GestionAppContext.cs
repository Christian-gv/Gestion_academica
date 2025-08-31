using Microsoft.EntityFrameworkCore;
using Gestion_academica.Models;

namespace Gestion_academica.config
{

    public class GestionAppContext : DbContext
    {

        public GestionAppContext(DbContextOptions<GestionAppContext> options) : base(options) { }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<Nota> Notas { get; set; }
    }

}
