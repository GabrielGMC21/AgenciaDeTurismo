using AgenciaDeTurismo.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgenciaDeTurismo.Data
{
    public class AgenciaDeTurismoContext(DbContextOptions<AgenciaDeTurismoContext> options) : IdentityDbContext<Cliente>(options)
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Destino> Destinos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    }
}
