using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Employee;
using MediatR;

namespace Application.Features.EmployeeFeatures.Command
{
    public class CreateEmployeeCommand : IRequest<GetEmployeesDto>
    {
        public CreateEmployeeDto CreateEmployee { get; }
        public CreateEmployeeCommand(CreateEmployeeDto createEmployeeDto)
        {
            CreateEmployee = createEmployeeDto;
        }
        public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, GetEmployeesDto>
        {
            private readonly IEmployeeService _employeeService;

            public CreateEmployeeCommandHandler(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }

            public async Task<GetEmployeesDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
            {
                return await _employeeService.AddEmployee(request.CreateEmployee);
            }
        }

    }
}
