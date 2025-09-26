using Application.Interfaces.IServices;
using HotelAPI.DTOs.Reviews;
using MediatR;

namespace Application.Features.ReviewFeatures.Query
{
    public class GetAllReviewsQuery: IRequest<IEnumerable<GetReviewDto>>
    {
        public class GetAllReviewsQueryHandler : IRequestHandler<GetAllReviewsQuery, IEnumerable<GetReviewDto>>
        {
            private readonly IReviewService _reviewService;
            public GetAllReviewsQueryHandler(IReviewService reviewService)
            {
                _reviewService = reviewService;
            }
            public async Task<IEnumerable<GetReviewDto>> Handle(GetAllReviewsQuery request, CancellationToken cancellationToken)
            {
                return await _reviewService.GetAllReviews();
            }
        }
    }
    
}
