using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.Enum;

namespace Application.DTOs.Booking
{
    public class UpdateBookingByUserIdDto
    {
        public Guid bookingUid { get; set; }
        public int bookingIntegerId { get; set; }
        public int UserID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
