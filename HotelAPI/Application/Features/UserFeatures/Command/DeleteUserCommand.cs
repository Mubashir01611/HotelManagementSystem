using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.UserFeatures.Command
{
    public class DeleteUserCommand : IRequest<bool>
    {
        public int Id { get; set; }


        public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
        {
            private readonly IUserService _userService;

            public DeleteUserCommandHandler(IUserService userService)
            {
                _userService = userService;
            }

            public Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
            {
                return _userService.DeleteUser(request.Id);
            }
        }
    }
}
