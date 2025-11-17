using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SubjectCredit",
                table: "Subjecttbl",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Subjecttbl",
                columns: new[] { "SubjectId", "SubjectCode", "SubjectCredit", "SubjectDescription", "SubjectName" },
                values: new object[,]
                {
                    { 1, "C1", 10, "Numbers related", "Maths" },
                    { 2, "C1", 5, "Chemicals related", "Chemistry" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subjecttbl",
                keyColumn: "SubjectId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Subjecttbl",
                keyColumn: "SubjectId",
                keyValue: 2);

            migrationBuilder.AlterColumn<string>(
                name: "SubjectCredit",
                table: "Subjecttbl",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
