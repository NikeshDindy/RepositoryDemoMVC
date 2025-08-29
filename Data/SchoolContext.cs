using Microsoft.EntityFrameworkCore;
using RepoDemo.Models;

namespace RepoDemo.Data
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() { }

        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }

        public DbSet<Student> StudentsDataSet { get; set; }
        public DbSet<Course> CoursesDataSet { get; set; }

        public DbSet<Teacher> TeachersDataSet { get; set; }

        public DbSet<Enrollment> EnrollmentsDataSet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);
        }
    }
}
