using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TollSystemWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class Transaction_A1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Vehicles_VehicleId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_VehicleId",
                table: "Transactions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Transactions_VehicleId",
                table: "Transactions",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Vehicles_VehicleId",
                table: "Transactions",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
