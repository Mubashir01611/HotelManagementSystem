using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Complaints;
using MediatR;

namespace Application.Features.ComplaintFeatures.Query
{
    public class GetAllComplaintsQuery : IRequest<IEnumerable<GetComplaintDto>>
    {
        public class GetAllComplaintsQueryHandler : IRequestHandler<GetAllComplaintsQuery, IEnumerable<GetComplaintDto>>
        {
            private readonly IComplaintService _complaintService;

            public GetAllComplaintsQueryHandler(IComplaintService complaintService)
            {
                _complaintService = complaintService;
            }

            public async Task<IEnumerable<GetComplaintDto>> Handle(GetAllComplaintsQuery request, CancellationToken cancellationToken)
            {
                return await _complaintService.GetAllComplaints();
            }
        }
    }
}
