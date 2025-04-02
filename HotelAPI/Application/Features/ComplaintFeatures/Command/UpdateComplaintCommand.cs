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
    public class UpdateComplaintCommand : IRequest<GetComplaintDto>

    {
        private readonly UpdateComplaintDto updateComplaint;
        public int Id { get; }

        public UpdateComplaintCommand(UpdateComplaintDto updateComplaintDto,int id)
        {
            updateComplaint = updateComplaintDto;
            Id = id;
        }

        public class UpdateComplaintCommandHandler : IRequestHandler<UpdateComplaintCommand, GetComplaintDto>
        {
            private readonly IComplaintService _complaintService;

            public UpdateComplaintCommandHandler(IComplaintService complaintService)
            {
                _complaintService = complaintService;
            }

            public async Task<GetComplaintDto> Handle(UpdateComplaintCommand request, CancellationToken cancellationToken)
            {
                    return await _complaintService.UpdateComplaint(request.Id, request.updateComplaint);
            }
        }
    }
}
