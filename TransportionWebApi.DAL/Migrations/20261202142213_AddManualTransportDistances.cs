using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransportionWebApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddManualTransportDistances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CompanyPickupDistanceKm",
                table: "Transports",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PickupDeliveryDistanceKm",
                table: "Transports",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyPickupDistanceKm",
                table: "Transports");

            migrationBuilder.DropColumn(
                name: "PickupDeliveryDistanceKm",
                table: "Transports");
        }
    }
}
