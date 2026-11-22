using Application.Interfaces.IServices;
using HotelAPI.DTOs.User;
using MediatR;

namespace Application.Features.UserFeatures.Query
{
    public class GetAllUsersQuery : IRequest<IEnumerable<GetUserDto>>
    {
        public bool IncludeDeleted { get; init; }

        public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<GetUserDto>>
        {
            private readonly IUserService _userService;
            public GetAllUsersQueryHandler(IUserService userService)
            {
                _userService = userService;
            }
            public async Task<IEnumerable<GetUserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
            {
                return await _userService.GetAllUsers(request.IncludeDeleted);
            }
        }
    }
}
