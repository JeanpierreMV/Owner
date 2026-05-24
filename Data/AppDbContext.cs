using Uproyecto.Models;
using Microsoft.EntityFrameworkCore;

namespace Uproyecto.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Empresa> Empresa { get; set; }
        public DbSet<Egresado> Egresado { get; set; }

    }
}
