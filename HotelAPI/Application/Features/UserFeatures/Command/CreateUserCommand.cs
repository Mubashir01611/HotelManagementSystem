 
using Application.Interfaces.IServices;
using HotelAPI.DTOs.User;
using MediatR;

namespace Application.Features.UserFeatures.Command
{
    public class CreateUserCommand : IRequest<GetUserDto>
    {
        public CreateUserDto Dto { get; }

        public CreateUserCommand(CreateUserDto createUser)
        {
            Dto = createUser;
        }

        public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand,GetUserDto>
        {
            private readonly IUserService _userService;
            public CreateUserCommandHandler(IUserService userService)
            {
                _userService = userService;
            }
            public async Task<GetUserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
            {
                return await _userService.AddUser(request.Dto);
            }
        }

 
    }
}
