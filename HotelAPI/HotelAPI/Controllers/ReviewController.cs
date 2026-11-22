using Application.Features.ReviewFeatures.Command;
using Application.Features.ReviewFeatures.Query;
using AutoMapper;
using HotelAPI.DTOs.Reviews;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class ReviewController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly IBaseRepository<Reviews> _reviewRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public ReviewController(IMediator mediator,IBaseRepository<Reviews> reviewRepository, IUserRepository userRepository, IRoomRepository roomRepository,IMapper mapper)
        {
            _mediator = mediator;
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        [HttpPost("AddReview")]
        public async Task<IActionResult> Add(CreateReviewsDto createReviewDto)
        {
            createReviewDto.UserID = CurrentUserId;

          var command = new CreateReviewCommand(createReviewDto);
            var review = await _mediator.Send(command);
            return Ok(review);
        }

        [AllowAnonymous]
        [HttpGet("GetAllReviews")]
        public async Task<IActionResult> GetAll()
        {
          var query = new GetAllReviewsQuery();
            var reviewDto = await _mediator.Send(query);
            return Ok(reviewDto);
        }

        [AllowAnonymous]
        [HttpPost("GetReviewById")]
        public async Task<IActionResult> GetById(int id)
        {
          var query = new GetReviewByIdQuery(id);
            var reviewDetail = await _mediator.Send(query);
            return Ok(reviewDetail);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateReview")]
        public async Task<IActionResult> Update(int id,UpdateReviewDto updateReviewDto)
        {
            var command = new UpdateReviewCommand(id, updateReviewDto);
            var updatedReview = await _mediator.Send(command);
            return Ok(updatedReview);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteReview")]
        public async Task<IActionResult> Delete(int id)
        {
           var command = new DeleteReviewCommand(id);
            await _mediator.Send(command);
            return Ok("Review Deleted Successfully");
        }
    }
}
