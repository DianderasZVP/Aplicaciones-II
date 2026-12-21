using ApiAutoRentPeru.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAutoRentPeru.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}
