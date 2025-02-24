using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.User
{
    public class DetailUserDto
    {
      
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; } 
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
