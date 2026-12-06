using HotelAPI.Enum;

namespace HotelAPI.DTOs.Room
{
    // One card on the guest-facing Rooms page: a room type with how many of its rooms can be booked.
    public class RoomCategoryDto
    {
        public RoomType RoomType { get; set; }
        // Lowest nightly price among the bookable rooms of this type; 0 when the type has no bookable rooms.
        public decimal PricePerNight { get; set; }
        // Rooms of this type that are open for booking (not under maintenance).
        public int TotalRooms { get; set; }
        // Of those, rooms with no overlapping booking for the requested dates.
        public int AvailableRooms { get; set; }
    }
}
