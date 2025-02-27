using HotelAPI.DTOs.Employee;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class EmployeeController : BaseController
    {
        private readonly IBaseRepository<Employees> _employeeRepository;

        public EmployeeController(IBaseRepository<Employees> employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Add(CreateEmployeeDto createEmployeeDto)
        {
            var employee = new Employees
            {
                EmployeeID = createEmployeeDto.ID,
                FullName = createEmployeeDto.FullName,
                Email = createEmployeeDto.Email,
                PhoneNumber = createEmployeeDto.PhoneNumber, 
                Salary = createEmployeeDto.Salary, 
                Role = createEmployeeDto.Role,
            };
            await _employeeRepository.AddAsync(employee);
            return Ok(employee);
        }

        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeRepository.GetAllAsync();
            return Ok(employees);
        }

        [HttpPost("GetEmployeeById")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            return Ok(employee);
        }

        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> Update(UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = new Employees
            {
                EmployeeID = updateEmployeeDto.ID,
                FullName = updateEmployeeDto.FullName,
                Email = updateEmployeeDto.Email,
                PhoneNumber = updateEmployeeDto.PhoneNumber,
                Salary = updateEmployeeDto.Salary,
                Role = updateEmployeeDto.Role,
            };
            await _employeeRepository.UpdateAsync(employee);
            return Ok(employee);
        }


        [HttpDelete("DeleteEmployee")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            await _employeeRepository.DeleteAsync(employee);
            return Ok(employee);
        }

    }
}
