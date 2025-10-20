using Microsoft.EntityFrameworkCore;

namespace PWD.Models
{
    public class Context:DbContext
    {
        public Context( ) // inject
        {

        }
        public Context(DbContextOptions<Context> options ):base(options) // inject
        {

        }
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
             new Course { ID = 2, Name = "JavaScript", Degree = 100, DepartmentID = 2, Hours = 6, MinDegree = 60 }
               );
            modelBuilder.Entity<Course>().HasData(
             new Course { ID = 3, Name = "Java", Degree = 100, DepartmentID = 3, Hours = 60, MinDegree = 50 }
               );
            modelBuilder.Entity<Course>().HasData(
            new Course { ID = 4, Name = "C# Fundamentals", Degree = 100, MinDegree = 50, Hours = 40, DepartmentID = 1 },
            new Course { ID = 5, Name = "ASP.NET MVC", Degree = 100, MinDegree = 50, Hours = 50, DepartmentID = 1 },
            new Course { ID = 6, Name = "Entity Framework Core", Degree = 100, MinDegree = 50, Hours = 35, DepartmentID = 1 },
            new Course { ID = 7, Name = "Angular Basics", Degree = 100, MinDegree = 50, Hours = 45, DepartmentID = 2 },
            new Course { ID = 8, Name = "React with TypeScript", Degree = 100, MinDegree = 50, Hours = 45, DepartmentID = 2 },
            new Course { ID = 9, Name = "SQL & Database Design", Degree = 100, MinDegree = 50, Hours = 30, DepartmentID = 3 },
            new Course { ID = 10, Name = "Software Testing", Degree = 100, MinDegree = 50, Hours = 25, DepartmentID = 3 }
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
            new Trainee { ID=1,Name= "Hamamoa" , Address="Assuit" , Grade=1, Image= "1.jpg" , DepartmentID = 1   }

           );
            modelBuilder.Entity<Trainee>().HasData(
            new Trainee { ID = 2, Name = "Sawan", Address = "Alex", Grade = 2, Image = "2.jpg", DepartmentID = 2 }

                );
            modelBuilder.Entity<Trainee>().HasData(
            new Trainee { ID = 3, Name = "Sara", Address = "Cairo", Grade = 3, Image = "3.jpg", DepartmentID = 3 }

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



            modelBuilder.Entity<Trainee>().HasData(
                new Trainee { ID = 4, Name = "Ahmed Khaled", Image = "ahmed.jpg", Address = "Cairo", Grade = 85, DepartmentID = 1 },
                new Trainee { ID = 5, Name = "Sara Mohamed", Image = "sara.jpg", Address = "Giza", Grade = 90, DepartmentID = 1 },
                new Trainee { ID = 6, Name = "Omar Ali", Image = "omar.jpg", Address = "Alexandria", Grade = 75, DepartmentID = 1 },
                new Trainee { ID = 7, Name = "Mina Adel", Image = "mina.jpg", Address = "Cairo", Grade = 88, DepartmentID = 2 },
                new Trainee { ID = 8, Name = "Nourhan Tarek", Image = "nour.jpg", Address = "Mansoura", Grade = 92, DepartmentID = 2 },
                new Trainee { ID = 9, Name = "Mostafa Mahmoud", Image = "mostafa.jpg", Address = "Tanta", Grade = 81, DepartmentID = 2 },
                new Trainee { ID = 10, Name = "Hana Fathy", Image = "hana.jpg", Address = "Cairo", Grade = 77, DepartmentID = 2 },
                new Trainee { ID = 11, Name = "Karim Reda", Image = "karim.jpg", Address = "Aswan", Grade = 70, DepartmentID = 3 },
                new Trainee { ID = 12, Name = "Aya Samir", Image = "aya.jpg", Address = "Cairo", Grade = 89, DepartmentID = 3 },
                new Trainee { ID = 13, Name = "Eslam Hassan", Image = "eslam.jpg", Address = "Giza", Grade = 83, DepartmentID = 3 },
                new Trainee { ID = 14, Name = "Marina Nabil", Image = "marina.jpg", Address = "Cairo", Grade = 95, DepartmentID = 1 },
                new Trainee { ID = 15, Name = "Adel Saad", Image = "adel.jpg", Address = "Sohag", Grade = 80, DepartmentID = 1 },
                new Trainee { ID = 16, Name = "Laila Ahmed", Image = "laila.jpg", Address = "Alexandria", Grade = 87, DepartmentID = 2 },
                new Trainee { ID = 17, Name = "Youssef Ibrahim", Image = "youssef.jpg", Address = "Cairo", Grade = 73, DepartmentID = 2 },
                new Trainee { ID = 18, Name = "Dina Magdy", Image = "dina.jpg", Address = "Giza", Grade = 90, DepartmentID = 3 },
                new Trainee { ID = 19, Name = "Tamer Hany", Image = "tamer.jpg", Address = "Beni Suef", Grade = 78, DepartmentID = 3 },
                new Trainee { ID = 20, Name = "Farah Adel", Image = "farah.jpg", Address = "Cairo", Grade = 91, DepartmentID = 3 }
            );

            // ====== Seed CrsResults ======
            modelBuilder.Entity<CrsResult>().HasData(
                new CrsResult { ID = 4, Degree = 80, CourseID = 4, TraineeID = 4 },
                new CrsResult { ID = 5, Degree = 45, CourseID = 5, TraineeID = 5 },
                new CrsResult { ID = 6, Degree = 65, CourseID = 6, TraineeID = 6 },
                new CrsResult { ID = 7, Degree = 90, CourseID = 7, TraineeID = 7 },
                new CrsResult { ID = 8, Degree = 40, CourseID = 8, TraineeID = 8 },
                new CrsResult { ID = 9, Degree = 70, CourseID = 9, TraineeID = 9 },
                new CrsResult { ID = 10, Degree = 85, CourseID = 10, TraineeID = 10 },
                new CrsResult { ID = 11, Degree = 30, CourseID = 4, TraineeID = 11 },
                new CrsResult { ID = 12, Degree = 92, CourseID = 5, TraineeID = 12 },
                new CrsResult { ID = 13, Degree = 20, CourseID = 6, TraineeID = 13 },
                new CrsResult { ID = 14, Degree = 98, CourseID = 7, TraineeID = 14 },
                new CrsResult { ID = 15, Degree = 75, CourseID = 8, TraineeID = 15 },
                new CrsResult { ID = 16, Degree = 10, CourseID = 9, TraineeID = 16 },
                new CrsResult { ID = 17, Degree = 69, CourseID = 10, TraineeID = 17 },
                new CrsResult { ID = 18, Degree = 93, CourseID = 4, TraineeID = 18 },
                new CrsResult { ID = 19, Degree = 5, CourseID = 5, TraineeID = 19 },
                new CrsResult { ID = 20, Degree = 35, CourseID = 6, TraineeID = 20 }
            );
            modelBuilder.Entity<CrsResult>().HasData(
                new CrsResult { ID = 21, Degree = 80, CourseID = 1, TraineeID = 2 },
                new CrsResult { ID = 22, Degree = 45, CourseID = 2, TraineeID = 1 },
                new CrsResult { ID = 23, Degree = 65, CourseID = 3, TraineeID = 1 },
                new CrsResult { ID = 24, Degree = 90, CourseID = 4, TraineeID = 1 },
                new CrsResult { ID = 25, Degree = 40, CourseID = 5, TraineeID = 2 },
                new CrsResult { ID = 26, Degree = 70, CourseID = 6, TraineeID = 2 },
                new CrsResult { ID = 27, Degree = 30, CourseID = 7, TraineeID = 1 }
                
            );
        }

    }
}
