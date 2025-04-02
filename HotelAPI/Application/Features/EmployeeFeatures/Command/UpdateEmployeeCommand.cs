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
    public class UpdateEmployeeCommand : IRequest<GetEmployeesDto>
    {
        public UpdateEmployeeDto UpdateEmployee { get; }
        public int Id { get; }
        public UpdateEmployeeCommand(UpdateEmployeeDto updateEmployeeDto, int id)
        {
            UpdateEmployee = updateEmployeeDto;
            Id = id;
        }

        public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, GetEmployeesDto>
        {
            private readonly IEmployeeService _employeeService;
            public UpdateEmployeeCommandHandler(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }
            public async Task<GetEmployeesDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
            {
                return await _employeeService.UpdateEmployee(request.Id, request.UpdateEmployee);
            }
        }

    }
}
