using LapNova_backend.Models.AuthenticationModel;
using Microsoft.EntityFrameworkCore;

namespace LapNova_backend.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }
        public DbSet<RegisterAuth> Registers { get; set; }

    }
}
