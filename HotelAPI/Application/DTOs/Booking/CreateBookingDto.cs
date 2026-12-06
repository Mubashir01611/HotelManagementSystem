namespace HotelAPI.DTOs.Booking
{
    public class CreateBookingDto
    {
        // Either a specific room (staff), or a room type (guests) in which case the server picks a free room of that type.
        public int RoomID { get; set; }
        public HotelAPI.Enum.RoomType? RoomType { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
    }
}
