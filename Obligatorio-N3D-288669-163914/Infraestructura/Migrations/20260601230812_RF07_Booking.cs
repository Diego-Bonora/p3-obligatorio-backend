using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class RF07_Booking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_CelestialObjects_CelestialObjectId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Loans_LoanId",
                table: "Bookings");

            migrationBuilder.AddColumn<string>(
                name: "AIDetail",
                table: "Bookings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AIIndicator",
                table: "Bookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_CelestialObjects_CelestialObjectId",
                table: "Bookings",
                column: "CelestialObjectId",
                principalTable: "CelestialObjects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Loans_LoanId",
                table: "Bookings",
                column: "LoanId",
                principalTable: "Loans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_CelestialObjects_CelestialObjectId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Loans_LoanId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "AIDetail",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "AIIndicator",
                table: "Bookings");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_CelestialObjects_CelestialObjectId",
                table: "Bookings",
                column: "CelestialObjectId",
                principalTable: "CelestialObjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Loans_LoanId",
                table: "Bookings",
                column: "LoanId",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
