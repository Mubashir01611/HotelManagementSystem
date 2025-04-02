using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Complaints;
using MediatR;

namespace Application.Features.ComplaintFeatures.Command
{
    public class CreateComplaintCommand : IRequest<GetComplaintDto>
    {
        public CreateComplaintDto CreateComplaint { get; }
        public CreateComplaintCommand(CreateComplaintDto createComplaintDto)
        {
            CreateComplaint = createComplaintDto;
        }

        public class CreateComplaintCommandHandler : IRequestHandler<CreateComplaintCommand, GetComplaintDto>
        {
            private readonly IComplaintService _complaintService;
            public CreateComplaintCommandHandler(IComplaintService complaintService)
            {
                _complaintService = complaintService;
            }
            public async Task<GetComplaintDto> Handle(CreateComplaintCommand request, CancellationToken cancellationToken)
            {
                return await _complaintService.AddComplaint(request.CreateComplaint);
            }
        }

    }
}
