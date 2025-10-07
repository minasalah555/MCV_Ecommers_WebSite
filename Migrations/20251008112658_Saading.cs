using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PWD.Migrations
{
    /// <inheritdoc />
    public partial class Saading : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "ID", "Manager", "Name" },
                values: new object[,]
                {
                    { 1, "Mina", "CS" },
                    { 2, "Saad", "MM" },
                    { 3, "Ali", "IS" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "ID", "Degree", "DepartmentID", "Hours", "MinDegree", "Name" },
                values: new object[,]
                {
                    { 1, 100, 1, 12, 60, "C#" },
                    { 2, 100, 2, 6, 90, "JavaScript" },
                    { 3, 100, 3, 60, 80, "Java" }
                });

            migrationBuilder.InsertData(
                table: "Trainees",
                columns: new[] { "ID", "Address", "DepartmentID", "Grade", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "Assuit", 1, 65, "1.jpg", "Hamamoa" },
                    { 2, "Alex", 2, 80, "2.jpg", "Sawan" },
                    { 3, "Cairo", 3, 70, "3.jpg", "Sara" }
                });

            migrationBuilder.InsertData(
                table: "CrsResults",
                columns: new[] { "ID", "CourseID", "Degree", "TraineeID" },
                values: new object[,]
                {
                    { 1, 1, 60, 1 },
                    { 2, 3, 80, 1 },
                    { 3, 2, 90, 3 }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "ID", "Address", "CourseID", "DepartmentID", "Image", "Name", "Salary" },
                values: new object[,]
                {
                    { 1, "Assuit", 1, 1, "1.jpg", "Jonh", 12122 },
                    { 2, "Alex", 3, 3, "2.jpg", "Charisten", 5665 },
                    { 3, "Mansour", 2, 2, "3.jpg", "Khalid", 4554 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "ID",
                keyValue: 3);
        }
    }
}
