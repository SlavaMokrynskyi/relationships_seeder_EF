using Microsoft.EntityFrameworkCore;
using relationships_seeder_EF.Entities;

namespace relationships_seeder_EF
{
    public class AppDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCard> StudentCards { get; set; }
        public DbSet<Student> Students{ get; set; }
        public DbSet<Teacher> Teachers{ get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=localhost;Database=EF_relationship;Trusted_Connection=True;TrustServerCertificate=True;"; optionsBuilder.UseSqlServer(connectionString);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .HasOne(e => e.StudentCard)
                .WithOne(e => e.Student)
                .HasForeignKey<StudentCard>(e => e.StudentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasMany(e => e.Courses)
                .WithMany(e => e.Students)
                .UsingEntity(j => j.ToTable("StudentCourses"));

            modelBuilder.Entity<Course>()
                .HasOne(e => e.Teacher)
                .WithMany(e => e.Courses)
                .HasForeignKey(e => e.TeacherId);
        }
    }
}
