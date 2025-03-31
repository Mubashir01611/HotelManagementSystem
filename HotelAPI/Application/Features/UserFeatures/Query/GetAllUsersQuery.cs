using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.User;
using MediatR;

namespace Application.Features.UserFeatures.Query
{
    public class GetAllUsersQuery : IRequest<IEnumerable<GetUserDto>>
    {
        public GetUserDto GetUser { get; }

        public GetAllUsersQuery(GetUserDto getUserDto)
        {
            GetUser = getUserDto;
        }

        public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<GetUserDto>>
        {
            private readonly IUserService _userService;
            public GetAllUsersQueryHandler(IUserService userService)
            {
                _userService = userService;
            }
            public async Task<IEnumerable<GetUserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
            {
                return await _userService.GetAllUsers();
            }
        }

    }
}
