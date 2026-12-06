using HotelAPI.Enum;

namespace Application.DTOs.Booking
{
    public class AdminBookingDto
    {
        public int BookingIntegerId { get; set; }
        public int UserID { get; set; }
        public string GuestName { get; set; } = "";
        public string GuestEmail { get; set; } = "";
        public bool GuestDeleted { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByName { get; set; }
        public int RoomID { get; set; }
        public string RoomNumber { get; set; } = "";
        public RoomType RoomType { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
