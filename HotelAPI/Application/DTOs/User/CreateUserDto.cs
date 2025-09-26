using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

public class CreateUserDto
{
    public int ID { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; }

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; }

    [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; }


    //[Required]
    //[EnumDataType(typeof(UserRole), ErrorMessage = "Invalid role. Allowed values: Admin, Receptionist, Customer.")]
    public UserRole Role { get; set; }

    [MaxLength(15)]
    public string PhoneNumber { get; set; }
}


