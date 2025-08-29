using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepoDemo.Migrations
{
    /// <inheritdoc />
    public partial class IntialCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoursesDataSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Credits = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoursesDataSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentsDataSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentsDataSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeachersDataSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachersDataSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnrollmentsDataSet",
                columns: table => new
                {
                    Enrollid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentsDataSet", x => x.Enrollid);
                    table.ForeignKey(
                        name: "FK_EnrollmentsDataSet_CoursesDataSet_CourseId",
                        column: x => x.CourseId,
                        principalTable: "CoursesDataSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EnrollmentsDataSet_StudentsDataSet_StudentId",
                        column: x => x.StudentId,
                        principalTable: "StudentsDataSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentsDataSet_CourseId",
                table: "EnrollmentsDataSet",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentsDataSet_StudentId",
                table: "EnrollmentsDataSet",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnrollmentsDataSet");

            migrationBuilder.DropTable(
                name: "TeachersDataSet");

            migrationBuilder.DropTable(
                name: "CoursesDataSet");

            migrationBuilder.DropTable(
                name: "StudentsDataSet");
        }
    }
}
