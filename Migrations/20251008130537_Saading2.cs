using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PWD.Migrations
{
    /// <inheritdoc />
    public partial class Saading2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "ID", "Address", "CourseID", "DepartmentID", "Image", "Name", "Salary" },
                values: new object[,]
                {
                    { 4, "Alex", 1, 3, "4.jpg", "Youssef", 454 },
                    { 5, "Cairo", 3, 1, "3.jpg", "Ibrahim", 545454 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "ID",
                keyValue: 5);
        }
    }
}
