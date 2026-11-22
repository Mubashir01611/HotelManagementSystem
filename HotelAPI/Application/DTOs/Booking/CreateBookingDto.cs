namespace HotelAPI.DTOs.Booking
{
    public class CreateBookingDto
    {
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
    }
}
