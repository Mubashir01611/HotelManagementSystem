using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using HotelAPI.DTOs.Reviews;
using MediatR;

namespace Application.Features.ReviewFeatures.Command
{
    public class CreateReviewCommand : IRequest<GetReviewDto>
    {
        public CreateReviewsDto CreateReview { get; }
        public CreateReviewCommand(CreateReviewsDto createReviewsDto)
        {
            CreateReview = createReviewsDto;
        }

        public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, GetReviewDto>
        {
            private readonly IReviewService _reviewService;
            public CreateReviewCommandHandler(IReviewService reviewService)
            {
                _reviewService = reviewService;
            }
            public async Task<GetReviewDto> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
            {
                return await _reviewService.AddReview(request.CreateReview);
            }
        }

    }
}
