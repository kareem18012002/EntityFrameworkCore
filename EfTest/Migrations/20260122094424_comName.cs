using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EfTest.Migrations
{
    /// <inheritdoc />
    public partial class comName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Students",
                newName: "fName");

            migrationBuilder.AddColumn<string>(
                name: "LName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "fullName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                computedColumnSql: "[fName] + ' ' +[LName]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fullName",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "LName",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "fName",
                table: "Students",
                newName: "Name");
        }
    }
}
