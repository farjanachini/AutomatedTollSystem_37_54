using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TollSystemWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class Vehicle_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerImgURL",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DisplayOnHomePage",
                table: "Vehicles",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerImgURL",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "DisplayOnHomePage",
                table: "Vehicles");
        }
    }
}
