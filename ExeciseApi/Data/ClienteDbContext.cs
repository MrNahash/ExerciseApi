using ExeciseApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExeciseApi.Data
{
    public class ClienteDbContext(DbContextOptions<ClienteDbContext> options) : DbContext(options)
    {
        public DbSet<Cliente> Clientes => Set<Cliente>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>().HasData(
            new Cliente
            {
                Id = 1,
                Nombre = "John Doe",
                Correo = "no.one@idkmail.com",
                Telefono = "123456789"
            },
            new Cliente
            {
                Id = 2,
                Nombre = "Jane Smith",
                Correo = "another.one@idkmail.com",
                Telefono = "987654321"
            },
            new Cliente
            {
                Id = 3,
                Nombre = "Alice Johnson",
                Correo = "alice.jsn@sublime.com",
                Telefono = "4444444444"
            }
            );
        }
    }

    
}
