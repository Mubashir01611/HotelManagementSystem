using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.ComplaintFeatures.Command
{
    public class DeleteComplaintCommand : IRequest<Unit>
    {
        public int Id { get; }
        public DeleteComplaintCommand(int id)
        {
            Id = id;
        }

        public class DeleteComplaintCommandHandler : IRequestHandler<DeleteComplaintCommand, Unit>
        {
            private readonly IComplaintService _complaintService;
            public DeleteComplaintCommandHandler(IComplaintService complaintService)
            {
                _complaintService = complaintService;
            }
            public async Task<Unit> Handle(DeleteComplaintCommand request, CancellationToken cancellationToken)
            {
                await _complaintService.DeleteComplaint(request.Id);
                return Unit.Value;
            }
        }

    }
}
