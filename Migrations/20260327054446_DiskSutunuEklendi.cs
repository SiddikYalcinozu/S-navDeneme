using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SınavDeneme.Migrations
{
    /// <inheritdoc />
    public partial class DiskSutunuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Ssd",
                table: "Bilgisayarlar",
                newName: "Disk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Disk",
                table: "Bilgisayarlar",
                newName: "Ssd");
        }
    }
}
