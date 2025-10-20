using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PWD.Migrations
{
    /// <inheritdoc />
    public partial class changeTrineData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 2,
                column: "MinDegree",
                value: 60);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 3,
                column: "MinDegree",
                value: 50);

            migrationBuilder.UpdateData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 1,
                column: "Grade",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 2,
                column: "Grade",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 3,
                column: "Grade",
                value: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 2,
                column: "MinDegree",
                value: 90);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 3,
                column: "MinDegree",
                value: 80);

            migrationBuilder.UpdateData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 1,
                column: "Grade",
                value: 65);

            migrationBuilder.UpdateData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 2,
                column: "Grade",
                value: 80);

            migrationBuilder.UpdateData(
                table: "Trainees",
                keyColumn: "ID",
                keyValue: 3,
                column: "Grade",
                value: 70);
        }
    }
}
