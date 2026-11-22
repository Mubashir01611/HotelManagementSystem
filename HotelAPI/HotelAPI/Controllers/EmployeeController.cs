using Application.Features.EmployeeFeatures.Command;
using Application.Features.EmployeeFeatures.Query;
using AutoMapper;
using HotelAPI.DTOs.Employee;
using HotelAPI.IRepository.Base;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    [Authorize(Roles = "Admin")]
    public class EmployeeController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly IBaseRepository<Employees> _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeController(IMediator mediator,IBaseRepository<Employees> employeeRepository,IMapper mapper)
        {
            _mediator = mediator;
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Add(CreateEmployeeDto createEmployeeDto)
        {
           var command = new CreateEmployeeCommand(createEmployeeDto);
            var employee = await _mediator.Send(command);
            return Ok(employee);
        }

        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult> GetAll()
        {
           var query = new GetAllEmployeeQuery();
            var employeeAdded = await _mediator.Send(query);
            return Ok(employeeAdded);
        }

        [HttpPost("GetEmployeeById")]
        public async Task<IActionResult> GetById(int id)
        {
           var query = new GetEmployeeByIdQuery(id);
            var employeeDetail = await _mediator.Send(query);
            return Ok(employeeDetail);
        }

        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> Update(int id,UpdateEmployeeDto updateEmployeeDto)
        {
           var command = new UpdateEmployeeCommand(updateEmployeeDto, id);
              await _mediator.Send(command);
            return Ok( "Employee Updated Successfully ");
        }


        [HttpDelete("DeleteEmployee")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteEmployeeCommand(id);
            await _mediator.Send(command);
            return Ok( "Employee Deleted Successfully ");
        }

    }
}
