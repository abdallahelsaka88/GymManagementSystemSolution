using GymManagementSystemSolution.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagementSystemSolution.DbContexts
{
    public class GymDbContext : DbContext
    {
        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            DbContextOptionsBuilder dbContextOptionsBuilder = optionsBuilder.UseSqlServer("Server=ABDALLAH/SQLEXPRESS01; Database=GymManagementSystem; Trusted_Connection=True; TrustServerCertificate=True");
        }
    }
}
