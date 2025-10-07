using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PWD.Migrations
{
    /// <inheritdoc />
    public partial class addDbSets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_Department_DepartmentID",
                table: "Course");

            migrationBuilder.DropForeignKey(
                name: "FK_CrsResult_Course_CourseID",
                table: "CrsResult");

            migrationBuilder.DropForeignKey(
                name: "FK_CrsResult_Trainee_TraineeID",
                table: "CrsResult");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructor_Course_CourseID",
                table: "Instructor");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructor_Department_DepartmentID",
                table: "Instructor");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainee_Department_DepartmentID",
                table: "Trainee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trainee",
                table: "Trainee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Instructor",
                table: "Instructor");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Department",
                table: "Department");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CrsResult",
                table: "CrsResult");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Course",
                table: "Course");

            migrationBuilder.RenameTable(
                name: "Trainee",
                newName: "Trainees");

            migrationBuilder.RenameTable(
                name: "Instructor",
                newName: "Instructors");

            migrationBuilder.RenameTable(
                name: "Department",
                newName: "Departments");

            migrationBuilder.RenameTable(
                name: "CrsResult",
                newName: "CrsResults");

            migrationBuilder.RenameTable(
                name: "Course",
                newName: "Courses");

            migrationBuilder.RenameIndex(
                name: "IX_Trainee_DepartmentID",
                table: "Trainees",
                newName: "IX_Trainees_DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Instructor_DepartmentID",
                table: "Instructors",
                newName: "IX_Instructors_DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Instructor_CourseID",
                table: "Instructors",
                newName: "IX_Instructors_CourseID");

            migrationBuilder.RenameIndex(
                name: "IX_CrsResult_TraineeID",
                table: "CrsResults",
                newName: "IX_CrsResults_TraineeID");

            migrationBuilder.RenameIndex(
                name: "IX_CrsResult_CourseID",
                table: "CrsResults",
                newName: "IX_CrsResults_CourseID");

            migrationBuilder.RenameIndex(
                name: "IX_Course_DepartmentID",
                table: "Courses",
                newName: "IX_Courses_DepartmentID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trainees",
                table: "Trainees",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Instructors",
                table: "Instructors",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departments",
                table: "Departments",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CrsResults",
                table: "CrsResults",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Departments_DepartmentID",
                table: "Courses",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResults_Courses_CourseID",
                table: "CrsResults",
                column: "CourseID",
                principalTable: "Courses",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResults_Trainees_TraineeID",
                table: "CrsResults",
                column: "TraineeID",
                principalTable: "Trainees",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_Courses_CourseID",
                table: "Instructors",
                column: "CourseID",
                principalTable: "Courses",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_Departments_DepartmentID",
                table: "Instructors",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Trainees_Departments_DepartmentID",
                table: "Trainees",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Departments_DepartmentID",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_CrsResults_Courses_CourseID",
                table: "CrsResults");

            migrationBuilder.DropForeignKey(
                name: "FK_CrsResults_Trainees_TraineeID",
                table: "CrsResults");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Courses_CourseID",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Departments_DepartmentID",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainees_Departments_DepartmentID",
                table: "Trainees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trainees",
                table: "Trainees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Instructors",
                table: "Instructors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departments",
                table: "Departments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CrsResults",
                table: "CrsResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.RenameTable(
                name: "Trainees",
                newName: "Trainee");

            migrationBuilder.RenameTable(
                name: "Instructors",
                newName: "Instructor");

            migrationBuilder.RenameTable(
                name: "Departments",
                newName: "Department");

            migrationBuilder.RenameTable(
                name: "CrsResults",
                newName: "CrsResult");

            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "Course");

            migrationBuilder.RenameIndex(
                name: "IX_Trainees_DepartmentID",
                table: "Trainee",
                newName: "IX_Trainee_DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Instructors_DepartmentID",
                table: "Instructor",
                newName: "IX_Instructor_DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_Instructors_CourseID",
                table: "Instructor",
                newName: "IX_Instructor_CourseID");

            migrationBuilder.RenameIndex(
                name: "IX_CrsResults_TraineeID",
                table: "CrsResult",
                newName: "IX_CrsResult_TraineeID");

            migrationBuilder.RenameIndex(
                name: "IX_CrsResults_CourseID",
                table: "CrsResult",
                newName: "IX_CrsResult_CourseID");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_DepartmentID",
                table: "Course",
                newName: "IX_Course_DepartmentID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trainee",
                table: "Trainee",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Instructor",
                table: "Instructor",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Department",
                table: "Department",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CrsResult",
                table: "CrsResult",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Course",
                table: "Course",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Course_Department_DepartmentID",
                table: "Course",
                column: "DepartmentID",
                principalTable: "Department",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResult_Course_CourseID",
                table: "CrsResult",
                column: "CourseID",
                principalTable: "Course",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResult_Trainee_TraineeID",
                table: "CrsResult",
                column: "TraineeID",
                principalTable: "Trainee",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructor_Course_CourseID",
                table: "Instructor",
                column: "CourseID",
                principalTable: "Course",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructor_Department_DepartmentID",
                table: "Instructor",
                column: "DepartmentID",
                principalTable: "Department",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Trainee_Department_DepartmentID",
                table: "Trainee",
                column: "DepartmentID",
                principalTable: "Department",
                principalColumn: "ID");
        }
    }
}
