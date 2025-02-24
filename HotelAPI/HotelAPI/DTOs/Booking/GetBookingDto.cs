using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelAPI.DTOs.Booking
{
    public class GetBookingDto
    {
      
        public int UserID { get; set; } 
        public int RoomID { get; set; } 
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}
