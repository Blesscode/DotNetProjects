using _02_Get_With_EntityFramework.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace _02_Get_With_EntityFramework.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<StudentEntity>StudentTbl { get; set; }

        //Set manual objs data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StudentEntity>().HasData(
                new StudentEntity
                {
                    Id = 1,
                    Name = "Isha",
                    Age = 1,
                    Sex = "F",
                    email = "123@gmail.com",
                    stream = "Maths"

                }
           );
        }
    }
}
