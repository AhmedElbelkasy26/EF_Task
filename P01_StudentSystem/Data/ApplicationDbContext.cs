using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<HomeWork> HomeWorks { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentCourse> StudentCourse { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=StudentProjects;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Student>(entity =>
            {
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .IsUnicode(true)
                    .IsRequired();

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsRequired(false);

                entity.Property(s => s.RegisteredOn)
                    .IsRequired();

                entity.Property(s => s.Birthday)
                    .IsRequired(false);
            });
            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(c => c.Name)
                    .HasMaxLength(80)
                    .IsUnicode(true)
                    .IsRequired();

                entity.Property(c => c.Description)
                    .IsUnicode(true)
                    .IsRequired(false);

                entity.Property(c => c.StartDate)
                    .IsRequired();

                entity.Property(c => c.EndDate)
                    .IsRequired();


            });

            modelBuilder.Entity<Resource>(entity =>
            {
                entity.Property(r => r.Name)
                    .HasMaxLength(50)
                    .IsUnicode(true)
                    .IsRequired();

                entity.Property(r => r.Url)
                    .IsUnicode(false)
                    .IsRequired();


            });

            modelBuilder.Entity<HomeWork>(entity =>
            {
                entity.Property(h => h.Content)
                   .IsUnicode(false)
                   .IsRequired();


            });



            // seeding data 

            // Seeding Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    Name = "Ahmed Ali",
                    PhoneNumber = "0101234567",
                    RegisteredOn = new DateTime(2025, 1, 10),
                    Birthday = new DateOnly(2000, 5, 15)
                },
                new Student
                {
                    StudentId = 2,
                    Name = "Mona Hassan",
                    PhoneNumber = null,
                    RegisteredOn = new DateTime(2025, 2, 5),
                    Birthday = null
                }
            );

            modelBuilder.Entity<StudentCourse>()
                .HasKey(e => new { e.StudentId, e.CourseId });

            
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    CourseId = 1,
                    Name = "C# Fundamentals",
                    Description = "Intro to C# programming",
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 4, 1),
                    Price = 2000
                },
                new Course
                {
                    CourseId = 2,
                    Name = "ASP.NET Core MVC",
                    Description = "Web development with ASP.NET Core",
                    StartDate = new DateTime(2025, 3, 1),
                    EndDate = new DateTime(2025, 5, 1),
                    Price = 3000
                }
            );

            
            modelBuilder.Entity<Resource>().HasData(
                new Resource
                {
                    ResourceId = 1,
                    Name = "C# Basics Video",
                    Url = "http://example.com/csharp-basics",
                    ResourceType = ResourceType.Video,
                    CourseId = 1
                },
                new Resource
                {
                    ResourceId = 2,
                    Name = "ASP.NET Slides",
                    Url = "http://example.com/aspnet-slides",
                    ResourceType = ResourceType.Presentation,
                    CourseId = 2
                }
            );

            
            modelBuilder.Entity<HomeWork>().HasData(
                new HomeWork
                {
                    HomeWorkId = 1,
                    Content = "csharp-task1.zip",
                    ContentType = ContentType.Zip,
                    SubmissionTime = new DateTime(2025, 2, 15, 10, 30, 0),
                    StudentId = 1,
                    CourseId = 1
                },
                new HomeWork
                {
                    HomeWorkId = 2,
                    Content = "mvc-assignment1.pdf",
                    ContentType = ContentType.Pdf,
                    SubmissionTime = new DateTime(2025, 3, 20, 14, 0, 0),
                    StudentId = 2,
                    CourseId = 2
                }
            );

            
            modelBuilder.Entity<StudentCourse>().HasData(
                 new StudentCourse { StudentId = 1, CourseId = 1 },
                       new StudentCourse { StudentId = 2, CourseId = 2 }
            );
        }
    }
    
}
