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
    public class DeleteEmployeeCommand : IRequest<Unit>
    {
        public int Id { get; }
        public DeleteEmployeeCommand(int id)
        {
            Id = id;
        }

        public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, Unit>
        {
            private readonly IEmployeeService _employeeService;
            public DeleteEmployeeCommandHandler(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }
            public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
            {
                await _employeeService.DeleteEmployee(request.Id);
                return Unit.Value;
            }
        }

    }
}
