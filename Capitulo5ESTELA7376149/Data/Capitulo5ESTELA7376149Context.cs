using Capitulo5ESTELA7376149.Models;
using Microsoft.EntityFrameworkCore;

namespace Capitulo5ESTELA7376149.Data
{
    public class Capitulo5ESTELA7376149Context : DbContext
    {
        public Capitulo5ESTELA7376149Context(DbContextOptions<Capitulo5ESTELA7376149Context> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleado { get; set; } = default!;
        public DbSet<Oficina> Oficina { get; set; } = default!;
        public DbSet<Cliente> Cliente { get; set; } = default!;
        public DbSet<EmpleadosContables> EmpleadosContables { get; set; } = default!;
        public DbSet<EmpleadoDeveloper> EmpleadoDeveloper { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmpleadosContables>().ToTable("EmpleadosContables");
            modelBuilder.Entity<EmpleadoDeveloper>().ToTable("EmpleadoDeveloper");
            modelBuilder.Entity<Empleado>().ToTable("Empleado");
            modelBuilder.Entity<Oficina>().ToTable("Oficina");
            modelBuilder.Entity<Cliente>().ToTable("Cliente");
        }
    }
}
