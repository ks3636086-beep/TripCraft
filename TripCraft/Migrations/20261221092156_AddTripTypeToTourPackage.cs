using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripCraft.Migrations
{
    /// <inheritdoc />
    public partial class AddTripTypeToTourPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TripType",
                table: "TourPackages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TripType",
                table: "TourPackages");
        }
    }
}
