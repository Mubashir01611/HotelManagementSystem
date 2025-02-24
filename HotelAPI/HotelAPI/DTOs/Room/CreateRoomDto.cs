using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Room
{
    public class CreateRoomDto
    {
        public int ID { get; set; }

        [Required, MaxLength(10)]
        public string RoomNumber { get; set; }

        [Required, MaxLength(50)]
        [EnumDataType(typeof(RoomType), ErrorMessage = "Invalid Type. Allowed values: Single, Double, Suite")]

        public RoomType RoomType { get; set; } // Example: Single, Double, Suite

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        [EnumDataType(typeof(RoomStatus), ErrorMessage = "Invalid Status. Allowed values: Available, Booked, Under Maintenance")]

        public RoomStatus Status { get; set; } = RoomStatus.Available; // Available, Booked, Under Maintenance
        public string RoomDetails { get; set; }
    }
   
   
  
}
