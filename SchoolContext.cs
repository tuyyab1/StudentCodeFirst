using Microsoft.EntityFrameworkCore;
using StudentCodeFirst.Models;

namespace StudentCodeFirst
{
    // The context tells Entity Framework which classes to turn into tables
    public class SchoolContext : DbContext
    {
        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<Grade> Grades { get; set; } = default!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
