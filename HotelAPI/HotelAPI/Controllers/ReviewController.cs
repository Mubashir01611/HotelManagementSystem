using AutoMapper;
using HotelAPI.DTOs.Reviews;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class ReviewController : BaseController
    {
        private readonly IBaseRepository<Reviews> _reviewRepository;
        private readonly IMapper _mapper;

        public ReviewController(IBaseRepository<Reviews> reviewRepository,IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        [HttpPost("AddReview")]
        public async Task<IActionResult> Add(CreateReviewsDto createReviewDto)
        {
            var review = _mapper.Map<Reviews>(createReviewDto);
            await _reviewRepository.AddAsync(review);
            return Ok(review);
        }

        [HttpGet("GetAllReviews")]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewRepository.GetAllAsync();
            var reviewDto = _mapper.Map<IEnumerable<GetReviewDto>>(reviews);
            return Ok(reviewDto);
        }

        [HttpPost("GetReviewById")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            var reviewDetail = _mapper.Map<GetReviewDto>(review);
            return Ok(reviewDetail);
        }

        [HttpPut("UpdateReview")]
        public async Task<IActionResult> Update(int id,UpdateReviewDto updateReviewDto)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
            {
                return NotFound("Review with this id can not found");
            }
             _mapper.Map(updateReviewDto, review);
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
