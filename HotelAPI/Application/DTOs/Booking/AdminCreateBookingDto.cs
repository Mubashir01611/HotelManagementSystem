using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace Application.DTOs.Booking
{
    public class AdminCreateBookingDto
    {
        // Exactly one of UserId (existing guest) or NewGuest must be provided.
        public int? UserId { get; set; }
        public NewGuestDto? NewGuest { get; set; }

        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.confirmed;
    }

    public class NewGuestDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [MaxLength(15)]
        public string? PhoneNumber { get; set; }
    }
}
