using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using MediatR;

namespace Application.Features.ReviewFeatures.Command
{
    public class DeleteReviewCommand : IRequest<Unit>
    {
        public int Id { get; }
        public DeleteReviewCommand(int id)
        {
            Id = id;
        }

        public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand, Unit>
        {
            private readonly IReviewService _reviewService;
            public DeleteReviewCommandHandler(IReviewService reviewService)
            {
                _reviewService = reviewService;
            }
            public async Task<Unit> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
            {
                await _reviewService.DeleteReview(request.Id);
                return Unit.Value;
            }
        }

    }
}
