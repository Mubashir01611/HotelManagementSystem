using HotelAPI.Enum;

namespace HotelAPI.DTOs.Employee
{
    public class DetailEmployeeDto
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public EmployeeRole Role { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
    }
}
