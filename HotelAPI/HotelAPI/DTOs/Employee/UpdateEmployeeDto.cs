using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Employee
{
    public class UpdateEmployeeDto
    {
        public int ID { get; set; }
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(15)]
        public string PhoneNumber { get; set; }

        [Required, MaxLength(50)]
        public EmployeeRole Role { get; set; } // Example: Manager, Receptionist, Housekeeping

        [Required]
        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }
    }
}
