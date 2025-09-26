using Application.Interfaces.IServices;
using HotelAPI.DTOs.Employee;
using MediatR;

namespace Application.Features.EmployeeFeatures.Query
{
    public class GetAllEmployeeQuery : IRequest<IEnumerable<GetEmployeesDto>>
    {
       public class GetAllEmployeeQueryHandler : IRequestHandler<GetAllEmployeeQuery, IEnumerable<GetEmployeesDto>>
        {
            private readonly IEmployeeService _employeeService;
            public GetAllEmployeeQueryHandler(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }
            public async Task<IEnumerable<GetEmployeesDto>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
            {
                return await _employeeService.GetAllEmployees();
            }
        }
    }
}
