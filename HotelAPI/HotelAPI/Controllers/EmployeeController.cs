using AutoMapper;
using HotelAPI.DTOs.Employee;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class EmployeeController : BaseController
    {
        private readonly IBaseRepository<Employees> _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeController(IBaseRepository<Employees> employeeRepository,IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Add(CreateEmployeeDto createEmployeeDto)
        {
            var employee = _mapper.Map<Employees>(createEmployeeDto);
            await _employeeRepository.AddAsync(employee);
            return Ok(employee);
        }

        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeRepository.GetAllAsync();
            var employeeDto = _mapper.Map<IEnumerable<GetEmployeesDto>>(employees);
            return Ok(employeeDto);
        }

        [HttpPost("GetEmployeeById")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound("Employee with this id is not Found");
            }
            var employeeDetail = _mapper.Map<GetEmployeesDto>(employee);
            return Ok(employeeDetail);
        }

        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> Update(int id,UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound("Employee with this id is not Found");
            }

            _mapper.Map(updateEmployeeDto, employee);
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
