using Microsoft.EntityFrameworkCore;

namespace PKCatalog.Models
{
    public class PKContext : DbContext
    {
        public PKContext(DbContextOptions<PKContext> options)
            : base(options) { }

        public DbSet<PKClass> Classes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PKClass>().HasData(
                new PKClass
                {
                    CourseId = 1,
                    Name = "Internet Programming",
                    Number = "CPSC-8720-02",
                    Department = "Computer Science",
                    Credit = 3,
                    Capacity = 20
                },
                new PKClass
                {
                    CourseId = 2,
                    Name = "Health Informatics",
                    Number = "HLIN-8001-01",
                    Department = "Health Informatics",
                    Credit = 3,
                    Capacity = 25
                }
            );
        }
    }
}




