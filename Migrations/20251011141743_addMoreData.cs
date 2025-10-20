using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PWD.Migrations
{
    /// <inheritdoc />
    public partial class addMoreData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "ID", "Degree", "DepartmentID", "Hours", "MinDegree", "Name" },
                values: new object[,]
                {
                    { 4, 100, 1, 40, 50, "C# Fundamentals" },
                    { 5, 100, 1, 50, 50, "ASP.NET MVC" },
                    { 6, 100, 1, 35, 50, "Entity Framework Core" },
                    { 7, 100, 2, 45, 50, "Angular Basics" },
                    { 8, 100, 2, 45, 50, "React with TypeScript" },
                    { 9, 100, 3, 30, 50, "SQL & Database Design" },
                    { 10, 100, 3, 25, 50, "Software Testing" }
                });

            migrationBuilder.InsertData(
                table: "Trainees",
                columns: new[] { "ID", "Address", "DepartmentID", "Grade", "Image", "Name" },
                values: new object[,]
                {
                    { 4, "Cairo", 1, 85, "ahmed.jpg", "Ahmed Khaled" },
                    { 5, "Giza", 1, 90, "sara.jpg", "Sara Mohamed" },
                    { 6, "Alexandria", 1, 75, "omar.jpg", "Omar Ali" },
                    { 7, "Cairo", 2, 88, "mina.jpg", "Mina Adel" },
                    { 8, "Mansoura", 2, 92, "nour.jpg", "Nourhan Tarek" },
                    { 9, "Tanta", 2, 81, "mostafa.jpg", "Mostafa Mahmoud" },
                    { 10, "Cairo", 2, 77, "hana.jpg", "Hana Fathy" },
                    { 11, "Aswan", 3, 70, "karim.jpg", "Karim Reda" },
                    { 12, "Cairo", 3, 89, "aya.jpg", "Aya Samir" },
                    { 13, "Giza", 3, 83, "eslam.jpg", "Eslam Hassan" },
                    { 14, "Cairo", 1, 95, "marina.jpg", "Marina Nabil" },
                    { 15, "Sohag", 1, 80, "adel.jpg", "Adel Saad" },
                    { 16, "Alexandria", 2, 87, "laila.jpg", "Laila Ahmed" },
                    { 17, "Cairo", 2, 73, "youssef.jpg", "Youssef Ibrahim" },
                    { 18, "Giza", 3, 90, "dina.jpg", "Dina Magdy" },
                    { 19, "Beni Suef", 3, 78, "tamer.jpg", "Tamer Hany" },
                    { 20, "Cairo", 3, 91, "farah.jpg", "Farah Adel" }
                });

            migrationBuilder.InsertData(
                table: "CrsResults",
                columns: new[] { "ID", "CourseID", "Degree", "TraineeID" },
                values: new object[,]
                {
                    { 4, 4, 80, 4 },
                    { 5, 5, 45, 5 },
                    { 6, 6, 65, 6 },
                    { 7, 7, 90, 7 },
                    { 8, 8, 40, 8 },
                    { 9, 9, 70, 9 },
                    { 10, 10, 85, 10 },
                    { 11, 4, 30, 11 },
                    { 12, 5, 92, 12 },
                    { 13, 6, 20, 13 },
                    { 14, 7, 98, 14 },
                    { 15, 8, 75, 15 },
                    { 16, 9, 10, 16 },
                    { 17, 10, 69, 17 },
                    { 18, 4, 93, 18 },
                    { 19, 5, 5, 19 },
                    { 20, 6, 35, 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 20);
        }
    }
}
