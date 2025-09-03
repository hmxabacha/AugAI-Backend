using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AugAI.Migrations
{
    /// <inheritdoc />
    public partial class CreateFilessss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Files_UserId",
                table: "Files");

            migrationBuilder.CreateIndex(
                name: "IX_Files_UserId_FileName",
                table: "Files",
                columns: new[] { "UserId", "FileName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Files_UserId_FileName",
                table: "Files");

            migrationBuilder.CreateIndex(
                name: "IX_Files_UserId",
                table: "Files",
                column: "UserId");
        }
    }
}
