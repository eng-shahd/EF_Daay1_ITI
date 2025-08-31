
using Microsoft.EntityFrameworkCore;
namespace EF_Daay1.DAL.DataBase.EFcontext
{
    internal class applecationContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=InStockDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entites.Employee>().ToTable("Employees");
        }
        public DbSet<Entites.Employee> Employees { get; set; }
         public DbSet<Entites.task> tasks { get; set;}

    }
}
