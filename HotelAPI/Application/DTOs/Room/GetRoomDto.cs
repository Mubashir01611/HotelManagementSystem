using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Room
{
    public class GetRoomDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public RoomType RoomType { get; set; } // Example: Single, Double, Suite
        public decimal PricePerNight { get; set; }
        public RoomStatus Status { get; set; }
        public string RoomDetails { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
