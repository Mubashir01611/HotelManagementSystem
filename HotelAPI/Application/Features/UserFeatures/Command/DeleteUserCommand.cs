using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.UserFeatures.Command
{
    public class DeleteUserCommand : IRequest<Unit>//The Unit type is used by MediatR to represent a void return type.
    {
        public int Id { get; set; }


        public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Unit>
        {
            private readonly IUserService _userService;

            public DeleteUserCommandHandler(IUserService userService)
            {
                _userService = userService;
            }

            public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
            {
                await _userService.DeleteUser(request.Id);
                return Unit.Value;
            }
        }
    }
}
