using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.DTOs.Reviews;

namespace Application.Interfaces.IServices
{
    public interface IReviewService
    {
        Task<GetReviewDto> AddReview(CreateReviewsDto createReviewDto);
        Task<IEnumerable<GetReviewDto>> GetAllReviews();
        Task<GetReviewDto> GetReviewById(int id);
        Task<GetReviewDto> UpdateReview(int id, UpdateReviewDto updateReviewDto);
        Task   DeleteReview(int id);
    }
}
