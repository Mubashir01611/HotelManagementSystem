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
    public class GetComplaintByIdQuery : IRequest<GetComplaintDto>
    {
        public int Id { get; }
        public GetComplaintByIdQuery(int id)
        {
            Id = id;
        }
        public class GetComplaintIdQueryHandler : IRequestHandler<GetComplaintByIdQuery, GetComplaintDto>
        {
            private readonly IComplaintService _complaintService;
            public GetComplaintIdQueryHandler(IComplaintService complaintService)
            {
                _complaintService = complaintService;
            }
            public async Task<GetComplaintDto> Handle(GetComplaintByIdQuery request, CancellationToken cancellationToken)
            {
                return await _complaintService.GetComplaintById(request.Id);
            }
        }

    }
}
