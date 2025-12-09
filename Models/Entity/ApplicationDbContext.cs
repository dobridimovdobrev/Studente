using Microsoft.EntityFrameworkCore;
namespace Studente.Models.Entity
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Studente> Studente { get; set; }
    }
}
