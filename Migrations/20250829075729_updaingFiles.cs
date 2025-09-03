using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AugAI.Migrations
{
    /// <inheritdoc />
    public partial class updaingFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "Files",
                newName: "FileUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileUrl",
                table: "Files",
                newName: "FilePath");
        }
    }
}
