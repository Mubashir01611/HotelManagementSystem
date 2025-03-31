using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.User;
using MediatR;

namespace Application.Features.UserFeatures.Command
{
    public class UpdateUserCommand : IRequest<GetUserDto>
    {
        public UpdateUserDto UpdateUser { get; }
        public int Id { get; }

        public UpdateUserCommand(UpdateUserDto updateUser,int id)
        {
            UpdateUser= updateUser;
            Id = id;
        }

    public class UpdatUserCommandHandler : IRequestHandler<UpdateUserCommand,GetUserDto>
    {
        private readonly IUserService _userService;

        public UpdatUserCommandHandler(IUserService userService)
        {
            _userService= userService;
        }

            public async Task<GetUserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
            {
                return await _userService.UpdateUser(request.Id,request.UpdateUser);
            }
        }
    }

}
