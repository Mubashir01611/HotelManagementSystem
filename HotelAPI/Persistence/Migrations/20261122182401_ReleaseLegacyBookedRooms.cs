using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelAPI.Migrations
{
    /// <inheritdoc />
    public partial class ReleaseLegacyBookedRooms : Migration
    {
        /// <inheritdoc />
        // Availability is now derived from booking date overlap, so RoomStatus.Booked (1) no longer
        // blocks a room; reset it to Available (0). UnderMaintenance (2) is left untouched.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Rooms SET Status = 0 WHERE Status = 1;");
        }

        // Not reversible: which rooms were previously flagged Booked is not recorded.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
