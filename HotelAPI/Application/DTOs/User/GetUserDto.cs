using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.User
{
    public class GetUserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; } // Admin, Receptionist, Customer
        public string PhoneNumber { get; set; }
        public string Token { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
