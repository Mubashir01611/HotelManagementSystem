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
    public class GetUserByIdQuery :IRequest<GetUserDto>
    {
        public int Id { get; set; }
        public GetUserByIdQuery(int id)
        {
            Id = id;
        }


        public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, GetUserDto>
        {
            private readonly IUserService _userService;
            public GetUserByIdQueryHandler(IUserService userService)
            {
                _userService = userService;
            }
            public async Task<GetUserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
            {
                return await _userService.GetUserById(request.Id);
            }
        }
    }
}
