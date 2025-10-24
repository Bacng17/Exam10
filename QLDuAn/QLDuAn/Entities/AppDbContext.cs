using Microsoft.EntityFrameworkCore;
using ndb_231230716_de02.Models;
using ndb_231230716_de02.Entities;

namespace ndb_231230716_de02.Entities
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<ndbCatalog> catalog { get; set; }
      
    }
}
