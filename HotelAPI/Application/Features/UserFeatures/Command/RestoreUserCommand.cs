using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.UserFeatures.Command
{
    public class RestoreUserCommand : IRequest<Unit>
    {
        public int Id { get; init; }

        public class RestoreUserCommandHandler : IRequestHandler<RestoreUserCommand, Unit>
        {
            private readonly IUserService _userService;

            public RestoreUserCommandHandler(IUserService userService)
            {
                _userService = userService;
            }

            public async Task<Unit> Handle(RestoreUserCommand request, CancellationToken cancellationToken)
            {
                await _userService.RestoreUser(request.Id);
                return Unit.Value;
            }
        }
    }
}
