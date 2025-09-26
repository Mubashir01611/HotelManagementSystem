using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.User;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.User;
using MediatR;

namespace Application.Features.UserFeatures.Query
{
    public class LoginQuery : IRequest<GetUserDto>
    {
        public LoginDto UserLoginDto { get; }
        public LoginQuery(LoginDto loginDto) 
        {
            UserLoginDto = loginDto;
        }

        public class LoginQueryHandler : IRequestHandler<LoginQuery, GetUserDto>
        {
            private readonly IUserService _userService;

            public LoginQueryHandler(IUserService userService)
            {
                _userService = userService;
            }

            public async Task<GetUserDto> Handle(LoginQuery request, CancellationToken cancellationToken)
            {
               return await _userService.Login(request.UserLoginDto);
            }
        }
    }
}
