using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stbl",
                columns: table => new
                {
                    SId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentName = table.Column<string>(name: "Student Name", type: "nvarchar(max)", nullable: false),
                    StudentPhone = table.Column<string>(name: "Student Phone", type: "nvarchar(max)", nullable: false),
                    StudentEmail = table.Column<string>(name: "Student Email", type: "nvarchar(max)", nullable: false),
                    StudentPassword = table.Column<string>(name: "Student Password", type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stbl", x => x.SId);
                });

            migrationBuilder.CreateTable(
                name: "Subjecttbl",
                columns: table => new
                {
                    SubjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubjectCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubjectDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubjectCredit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjecttbl", x => x.SubjectId);
                });

            migrationBuilder.CreateTable(
                name: "StudentEntitySubjectEntity",
                columns: table => new
                {
                    SSubjectsSubjectId = table.Column<int>(type: "int", nullable: false),
                    StudentsSId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentEntitySubjectEntity", x => new { x.SSubjectsSubjectId, x.StudentsSId });
                    table.ForeignKey(
                        name: "FK_StudentEntitySubjectEntity_Stbl_StudentsSId",
                        column: x => x.StudentsSId,
                        principalTable: "Stbl",
                        principalColumn: "SId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentEntitySubjectEntity_Subjecttbl_SSubjectsSubjectId",
                        column: x => x.SSubjectsSubjectId,
                        principalTable: "Subjecttbl",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentEntitySubjectEntity_StudentsSId",
                table: "StudentEntitySubjectEntity",
                column: "StudentsSId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentEntitySubjectEntity");

            migrationBuilder.DropTable(
                name: "Stbl");

            migrationBuilder.DropTable(
                name: "Subjecttbl");
        }
    }
}
