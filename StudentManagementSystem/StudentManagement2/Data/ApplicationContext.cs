using Microsoft.EntityFrameworkCore;
using StudentManagement2.Models.Entity;

namespace StudentManagement2.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> context):base(context) { }

        public DbSet<StudentEntity> Studenttbl { get; set; }
        public DbSet<SubjectEntity> Subjecttbl { get; set; }

        //MANUAL ADD DATA TO DB : configure tables, relationships, and seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //add data
            modelBuilder.Entity<SubjectEntity>().HasData(
                new SubjectEntity { SubjectId = 1, SubjectName = "Maths", SubjectCode = "C1", SubjectCredit = 10, SubjectDescription = "Numbers related" },
                 new SubjectEntity { SubjectId = 2, SubjectName = "Chemistry", SubjectCode = "C1", SubjectCredit = 5, SubjectDescription = "Chemicals related" }
                );
        }
    }
}
