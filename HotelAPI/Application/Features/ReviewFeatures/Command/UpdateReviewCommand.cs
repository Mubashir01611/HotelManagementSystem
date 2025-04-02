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
    public class UpdateReviewCommand : IRequest<GetReviewDto>
    {
        public int Id { get; }
        public UpdateReviewDto UpdateReview { get; }
        public UpdateReviewCommand(int id, UpdateReviewDto updateReviewDto)
        {
            Id = id;
            UpdateReview = updateReviewDto;
        }

        public class UpdateReviewCommandHandler : IRequestHandler<UpdateReviewCommand, GetReviewDto>
        {
            private readonly IReviewService _reviewService;
            public UpdateReviewCommandHandler(IReviewService reviewService)
            {
                _reviewService = reviewService;
            }
            public async Task<GetReviewDto> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
            {
                return await _reviewService.UpdateReview(request.Id, request.UpdateReview);
            }
        }

    }
}
