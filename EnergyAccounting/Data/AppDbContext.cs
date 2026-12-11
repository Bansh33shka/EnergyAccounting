using EnergyAccounting.Models;
using Microsoft.EntityFrameworkCore;

namespace EnergyAccounting
{
    public class AppDbContext : DbContext
    {
        public DbSet<MeterReading> Readings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EnergyAccountingDb;Trusted_Connection=True;");
        }
    }
}
