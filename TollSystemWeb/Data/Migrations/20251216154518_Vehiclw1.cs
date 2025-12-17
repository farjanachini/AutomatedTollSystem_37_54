using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TollSystemWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class Vehiclw1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Vehicles");
        }
    }
}
