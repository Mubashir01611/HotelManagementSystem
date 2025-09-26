using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

public class UpdateUserDto
{
    public int ID { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; }

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; }

    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string? Password { get; set; } // Nullable to allow partial updates

    [Required(ErrorMessage = "Role is required.")] // Ensures the field is not null
    [EnumDataType(typeof(UserRole), ErrorMessage = "Invalid role. Allowed values: Admin, Receptionist, Customer.")]
    public UserRole Role { get; set; }

    [MaxLength(15)]
    public string PhoneNumber { get; set; }
  
}

