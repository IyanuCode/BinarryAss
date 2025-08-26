using Microsoft.EntityFrameworkCore;

namespace BinarryAss.EntityFramwork
{
    public class FamilyDbContext : DbContext
    {
        public DbSet<Family> Families { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=FirstAssignment;Username=postgres;Password=Password");
        }
    }
}