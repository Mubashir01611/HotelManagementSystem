using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.DTOs.Employee;

namespace Application.Interfaces.IServices
{
    public interface IEmployeeService
    {
        Task<GetEmployeesDto> AddEmployee(CreateEmployeeDto createEmployeeDto);
        Task<IEnumerable<GetEmployeesDto>> GetAllEmployees();
        Task<GetEmployeesDto> GetEmployeeById(int id);
        Task<GetEmployeesDto> UpdateEmployee(int id, UpdateEmployeeDto updateEmployeeDto);
        Task DeleteEmployee(int id);
    }
}
