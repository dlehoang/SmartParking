using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartParking.Migrations
{
    /// <inheritdoc />
    public partial class FixBookingRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_ParkingSlots_ParkingSlotSlotId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ParkingSlotSlotId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ParkingSlotSlotId",
                table: "Bookings");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "ParkingLots",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_SlotId",
                table: "Bookings",
                column: "SlotId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_ParkingSlots_SlotId",
                table: "Bookings",
                column: "SlotId",
                principalTable: "ParkingSlots",
                principalColumn: "SlotId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_ParkingSlots_SlotId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_SlotId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "ParkingLots");

            migrationBuilder.AddColumn<int>(
                name: "ParkingSlotSlotId",
                table: "Bookings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ParkingSlotSlotId",
                table: "Bookings",
                column: "ParkingSlotSlotId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_ParkingSlots_ParkingSlotSlotId",
                table: "Bookings",
                column: "ParkingSlotSlotId",
                principalTable: "ParkingSlots",
                principalColumn: "SlotId");
        }
    }
}
