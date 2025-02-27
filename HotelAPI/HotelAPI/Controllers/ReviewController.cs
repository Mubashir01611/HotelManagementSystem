using HotelAPI.DTOs.Reviews;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class ReviewController : BaseController
    {
        private readonly IBaseRepository<Reviews> _reviewRepository;

        public ReviewController(IBaseRepository<Reviews> reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        [HttpPost("AddReview")]
        public async Task<IActionResult> Add(CreateReviewsDto createReviewDto)
        {
            var review = new Reviews
            {
                ReviewID = createReviewDto.ID,
                Rating = createReviewDto.Rating,
                Comment = createReviewDto.Comment,
                RoomID = createReviewDto.RoomID,
                UserID = createReviewDto.UserID,
            };
            await _reviewRepository.AddAsync(review);
            return Ok(review);
        }

        [HttpGet("GetAllReviews")]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewRepository.GetAllAsync();
            return Ok(reviews);
        }

        [HttpPost("GetReviewById")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            return Ok(review);
        }

        [HttpPut("UpdateReview")]
        public async Task<IActionResult> Update(int id,UpdateReviewDto updateReviewDto)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
            {
                return NotFound("Review with this id can not found");
            }
             review = new Reviews
            {
                ReviewID = updateReviewDto.ID,
                Rating = updateReviewDto.Rating,
                Comment = updateReviewDto.Comment,
                RoomID = updateReviewDto.RoomID,
                UserID = updateReviewDto.UserID,
            };
            await _reviewRepository.UpdateAsync(review);
            return Ok(review);
        }

        [HttpDelete("DeleteReview")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return NotFound("User with this id can not found");
            }
            await _reviewRepository.DeleteAsync(review);
            return Ok("Deleted Successfully");
        }
    }
}
