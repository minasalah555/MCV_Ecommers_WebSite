using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PWD.Migrations
{
    /// <inheritdoc />
    public partial class addMoreData1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CrsResults",
                columns: new[] { "ID", "CourseID", "Degree", "TraineeID" },
                values: new object[,]
                {
                    { 21, 1, 80, 2 },
                    { 22, 2, 45, 1 },
                    { 23, 3, 65, 1 },
                    { 24, 4, 90, 1 },
                    { 25, 5, 40, 2 },
                    { 26, 6, 70, 2 },
                    { 27, 7, 30, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "CrsResults",
                keyColumn: "ID",
                keyValue: 27);
        }
    }
}
