using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AugAI.Migrations
{
    /// <inheritdoc />
    public partial class CreateFilesTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Files",
                newName: "FileName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "Files",
                newName: "Name");
        }
    }
}
