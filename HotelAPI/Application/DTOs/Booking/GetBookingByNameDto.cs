using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.Enum;

namespace Application.DTOs.Booking
{
    public class GetBookingByNameDto
    {

        public Guid id { get; set; }
        public int bookingIntegerId { get; set; }

        public int UserID { get; set; }
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public decimal PricePerNight { get; set; }

        public RoomType RoomType { get; set; } // Example: Single, Double, Suite
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
