using ClienteCad.Models;
using Microsoft.EntityFrameworkCore;

namespace ClienteCad.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Cliente> clientes { get; set; }
    }
}
