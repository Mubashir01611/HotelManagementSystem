using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Booking
{
    public class GetBookingDto
    {
      
        public Guid id { get; set; } 
        public int bookingIntegerId { get; set; } 
        
        public int UserID { get; set; } 
        public int RoomID { get; set; } 
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}
