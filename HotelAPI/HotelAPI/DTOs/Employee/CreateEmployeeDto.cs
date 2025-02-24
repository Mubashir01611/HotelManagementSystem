using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Employee
{
    public class CreateEmployeeDto
    {
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(15)]
        public string PhoneNumber { get; set; }

        [Required, MaxLength(50)]
        public EmployeeRole Role { get; set; } = EmployeeRole.Housekeeping;// Example: Manager, Receptionist, Housekeeping

        [Required]
        public decimal Salary { get; set; }
    }
}
