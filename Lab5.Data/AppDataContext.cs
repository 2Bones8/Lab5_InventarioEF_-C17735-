using Microsoft.EntityFrameworkCore;
using Lab5.Data;

namespace Lab5.Data
{
    internal class AppDataContext : DbContext
    {

        // Constructor necesario para la Inyección de Dependencias
        public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
        {
        }

        // Esta propiedad se convertirá en la tabla "Productos" en la base de datos
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aquí podrías configurar detalles adicionales de la base de datos si fuera necesario
            // Por ahora, con el DbSet es suficiente para cumplir el laboratorio
        }

    }
}
