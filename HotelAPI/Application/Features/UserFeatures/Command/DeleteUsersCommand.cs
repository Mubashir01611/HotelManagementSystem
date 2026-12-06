using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.UserFeatures.Command
{
    public class DeleteUsersCommand : IRequest<int>
    {
        public IReadOnlyCollection<int> Ids { get; init; } = [];

        public class DeleteUsersCommandHandler : IRequestHandler<DeleteUsersCommand, int>
        {
            private readonly IUserService _userService;

            public DeleteUsersCommandHandler(IUserService userService)
            {
                _userService = userService;
            }

            public async Task<int> Handle(DeleteUsersCommand request, CancellationToken cancellationToken)
            {
                return await _userService.DeleteUsers(request.Ids);
            }
        }
    }
}
