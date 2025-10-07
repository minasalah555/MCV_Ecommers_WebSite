using Microsoft.EntityFrameworkCore;

namespace PWD.Models
{
    public class Context:DbContext
    {

        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<CrsResult> CrsResults { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .UseSqlServer(@"Data Source=localhost; initial Catalog =CenterCourses; Integrated Security=True;TrustServerCertificate=True; ");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                   .HasMany(d => d.Trainees)
                   .WithOne(t => t.Department)
                   .HasForeignKey(t => t.DepartmentID)
               .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Department>()
                 .HasMany(d => d.Instructors)
                 .WithOne(t => t.Department)
                 .HasForeignKey(s=>s.DepartmentID)
               .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Department>()
           .HasMany(d => d.Courses)
           .WithOne(c => c.Department)
           .HasForeignKey(c => c.DepartmentID)
               .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Course>()
                .HasMany(s => s.instructors)
                .WithOne(c => c.Course)
                .HasForeignKey(s => s.CourseID)
               .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Course>()
                .HasMany(c => c.CrsResults)
                .WithOne(cr => cr.Course)
                .HasForeignKey(c => c.CourseID)
               .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Trainee>()
               .HasMany(t => t.CrsResults)
               .WithOne(cr => cr.Trainee)
               .HasForeignKey(c => c.TraineeID)
               .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Department>().HasData(
                new Department { ID=1,Name="CS" , Manager = "Mina"}
                );
            modelBuilder.Entity<Department>().HasData(
               new Department { ID = 3, Name = "IS", Manager = "Ali" }
               );
            modelBuilder.Entity<Department>().HasData(
               new Department { ID = 2, Name = "MM", Manager = "Saad" }
               );

            modelBuilder.Entity<Course>().HasData(
             new Course { ID = 1, Name = "C#" , Degree=100, DepartmentID= 1 , Hours= 12, MinDegree=60}
             );
            modelBuilder.Entity<Course>().HasData(
             new Course { ID = 2, Name = "JavaScript", Degree = 100, DepartmentID = 2, Hours = 6, MinDegree = 90 }
               );
            modelBuilder.Entity<Course>().HasData(
             new Course { ID = 3, Name = "Java", Degree = 100, DepartmentID = 3, Hours = 60, MinDegree = 80 }
               );

            modelBuilder.Entity<Instructor>().HasData(
              new Instructor { ID=1 , Name="Jonh", Image="1.jpg" ,  CourseID=1, Salary=12122, Address= "Assuit" ,  DepartmentID=1 }

             );
            modelBuilder.Entity<Instructor>().HasData(
               new Instructor { ID=2 , Name="Charisten", Image="2.jpg" ,  CourseID=3, Salary=5665, Address= "Alex" ,  DepartmentID=3 }

                );
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { ID =3, Name = "Khalid", Image = "3.jpg", CourseID = 2, Salary = 4554, Address = "Mansour", DepartmentID = 2 }

               );
            modelBuilder.Entity<Instructor>().HasData(
              new Instructor { ID = 4, Name = "Youssef", Image = "4.jpg", CourseID = 1, Salary = 454, Address = "Alex", DepartmentID = 3 }

             );
            modelBuilder.Entity<Instructor>().HasData(
              new Instructor { ID = 5, Name = "Ibrahim", Image = "3.jpg", CourseID = 3, Salary = 545454, Address = "Cairo", DepartmentID = 1 }

             );

            modelBuilder.Entity<Trainee>().HasData(
            new Trainee { ID=1,Name= "Hamamoa" , Address="Assuit" , Grade=65, Image= "1.jpg" , DepartmentID = 1   }

           );
            modelBuilder.Entity<Trainee>().HasData(
            new Trainee { ID = 2, Name = "Sawan", Address = "Alex", Grade = 80, Image = "2.jpg", DepartmentID = 2 }

                );
            modelBuilder.Entity<Trainee>().HasData(
            new Trainee { ID = 3, Name = "Sara", Address = "Cairo", Grade = 70, Image = "3.jpg", DepartmentID = 3 }

               );


            modelBuilder.Entity<CrsResult>().HasData(
                new CrsResult { ID = 1 , CourseID = 1 , TraineeID = 1 , Degree = 60 }
                );
            modelBuilder.Entity<CrsResult>().HasData(
               new CrsResult { ID = 2, CourseID = 3, TraineeID = 1, Degree = 80 }
               );
            modelBuilder.Entity<CrsResult>().HasData(
               new CrsResult { ID = 3, CourseID = 2, TraineeID = 3, Degree = 90 }
               );

        }

    }
}
