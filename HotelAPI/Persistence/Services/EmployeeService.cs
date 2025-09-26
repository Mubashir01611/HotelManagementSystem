using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Employee;
using HotelAPI.IRepository.Base;

namespace Persistence.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IBaseRepository<Employees> _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeService(IBaseRepository<Employees> employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        public async Task<GetEmployeesDto> AddEmployee(CreateEmployeeDto createEmployeeDto)
        {
            var employee = _mapper.Map<Employees>(createEmployeeDto);
            await _employeeRepository.AddAsync(employee);
            return _mapper.Map<GetEmployeesDto>(employee);
        }

         public async Task<IEnumerable<GetEmployeesDto>> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAllAsync();
            var employeeDto = _mapper.Map<IEnumerable<GetEmployeesDto>>(employees);
            return  (employeeDto);
        }

         public async Task<GetEmployeesDto> GetEmployeeById(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
            {
                throw new Exception("Employee with this id is not Found");
            }
            var employeeDetail = _mapper.Map<GetEmployeesDto>(employee);
            return  (employeeDetail);
        }

         public async Task<GetEmployeesDto> UpdateEmployee(int id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
            {
                throw new Exception("Employee with this id is not Found");
            }

            _mapper.Map(updateEmployeeDto, employee);
            await _employeeRepository.UpdateAsync(employee);
            return _mapper.Map<GetEmployeesDto>(employee);
        }


         public async Task DeleteEmployee(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            await _employeeRepository.DeleteAsync(employee);
         }
    }
}
