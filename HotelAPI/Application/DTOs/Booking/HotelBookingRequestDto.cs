using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.Enum;

namespace Application.DTOs.Booking
{
    public class HotelBookingRequestDto
    {
            public int UserID { get; set; }
            public int RoomID { get; set; }

        public string Name { get; set; }

            [EmailAddress]
            public string Email { get; set; }

             public RoomType RoomType { get; set; } // e.g., "Deluxe", "Suite"

             public DateTime CheckIn { get; set; }

             public DateTime CheckOut { get; set; }
        
    }
}
