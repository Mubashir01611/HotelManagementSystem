using HotelAPI.Enum;

namespace HotelAPI.DTOs.Booking
{
    public class UpdateBookingDto
    {
        public Guid bookingUid { get; set; }
        public int UserID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
