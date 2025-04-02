using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Employee;
using MediatR;

namespace Application.Features.EmployeeFeatures.Query
{
    public class GetEmployeeByIdQuery : IRequest<GetEmployeesDto>
    {
        public int Id { get; }
        public GetEmployeeByIdQuery(int id)
        {
            Id = id;
        }

        public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, GetEmployeesDto>
        {
            private readonly IEmployeeService _employeeService;
            public GetEmployeeByIdQueryHandler(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }
            public async Task<GetEmployeesDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
            {
                return await _employeeService.GetEmployeeById(request.Id);
            }
        }

    }
}
