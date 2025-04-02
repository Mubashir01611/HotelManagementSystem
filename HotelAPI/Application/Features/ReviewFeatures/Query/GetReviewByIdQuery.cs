using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Reviews;
using MediatR;

namespace Application.Features.ReviewFeatures.Query
{
    public class GetReviewByIdQuery : IRequest<GetReviewDto>
    {
        public int Id { get; }
        public GetReviewByIdQuery(int id)
        {
            Id = id;        
        }

        public class GetReviewByIdQueryHandler : IRequestHandler<GetReviewByIdQuery, GetReviewDto>
        {
            private readonly IReviewService _reviewService;
            public GetReviewByIdQueryHandler(IReviewService reviewService)
            {
                _reviewService = reviewService;
            }
            public async Task<GetReviewDto> Handle(GetReviewByIdQuery request, CancellationToken cancellationToken)
            {
                return await _reviewService.GetReviewById(request.Id);
            }
        }
    }
}
