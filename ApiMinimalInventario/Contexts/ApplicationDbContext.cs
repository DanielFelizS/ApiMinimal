using ApiMinimalInventario.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiMinimalInventario.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Person> People { get; set; }

    }
}
