using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    /// <inheritdoc />
    public partial class FixKaryawanUserRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Nik",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Nik",
                table: "Users",
                column: "Nik",
                unique: true,
                filter: "[Nik] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Nik",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Nik",
                table: "Users",
                column: "Nik");
        }
    }
}
