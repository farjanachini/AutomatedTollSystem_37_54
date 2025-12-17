using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TollSystemWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class Violation_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Violations_Vehicles_VehicleId",
                table: "Violations");

            migrationBuilder.DropIndex(
                name: "IX_Violations_VehicleId",
                table: "Violations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Violations_VehicleId",
                table: "Violations",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Violations_Vehicles_VehicleId",
                table: "Violations",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
