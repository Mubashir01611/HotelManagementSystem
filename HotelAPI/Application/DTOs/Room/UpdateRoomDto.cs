using HotelAPI.Enum;

namespace HotelAPI.DTOs.Room
{
    public class UpdateRoomDto
    {
        public int ID { get; set; }
        public string RoomNumber { get; set; }
        public RoomType RoomType { get; set; }
        public decimal PricePerNight { get; set; }
        public RoomStatus Status { get; set; }
        public string RoomDetails { get; set; }
    }
}
