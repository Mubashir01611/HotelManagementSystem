using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Booking
{
    public class CreateBookingDto
    {
        public int ID { get; set; }
        public int UserID { get; set; }

        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        [Required, MaxLength(20)]
        [EnumDataType(typeof(BookingStatus) , ErrorMessage = "Invalid BookingStatus. Pending, Checked In, Checked Out, Cancelled ") ]
        public BookingStatus Status { get; set; } = BookingStatus.Pending; // Pending, Checked In, Checked Out, Cancelled

        public decimal? TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }
    }
     
}
