using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Reviews;
 using HotelAPI.IRepository.Review;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;

namespace Persistence.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public ReviewService(IReviewRepository reviewRepository, IUserRepository userRepository, IRoomRepository roomRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
            _roomRepository = roomRepository;
            _mapper = mapper;
        }
        public async Task<GetReviewDto> AddReview(CreateReviewsDto createReviewDto)
        {

            // Ensure the User exists
            var user = await _userRepository.GetByIdAsync(createReviewDto.UserID);
            if (user == null)
            {
                throw new Exception("User with this ID does not exist.");
            }

            // Ensure the Room exists
            var room = await _roomRepository.GetByIdAsync(createReviewDto.RoomID);
            if (room == null)
            {
                throw new Exception("Room with this ID does not exist.");
            }
            var review = _mapper.Map<Reviews>(createReviewDto);
            review.User = user;
            review.Room = room;
            await _reviewRepository.AddAsync(review);

             return _mapper.Map<GetReviewDto>(review);
        }

         public async Task<IEnumerable<GetReviewDto>> GetAllReviews()
        {
            var reviews = await _reviewRepository.GetAllAsync();
            var reviewDto = _mapper.Map<IEnumerable<GetReviewDto>>(reviews);
            return  (reviewDto);
        }

         public async Task<GetReviewDto> GetReviewById(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            var reviewDetail = _mapper.Map<GetReviewDto>(review);
            return  (reviewDetail);
        }

         public async Task< GetReviewDto> UpdateReview(int id, UpdateReviewDto updateReviewDto)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
            {
                throw new Exception("Review with this id can not found");
            }
            // Ensure the User exists
            var user = await _userRepository.GetByIdAsync(updateReviewDto.UserID);
            if (user == null)
            {
                throw new Exception("User with this ID does not exist.");
            }

            // Ensure the Room exists
            var room = await _roomRepository.GetByIdAsync(updateReviewDto.RoomID);
            if (room == null)
            {
                throw new Exception("Room with this ID does not exist.");
            }
            review.User = user;
            review.Room = room;
            _mapper.Map(updateReviewDto, review);
            await _reviewRepository.UpdateAsync(review);
            return _mapper.Map<GetReviewDto>(review);
        }

         public async Task DeleteReview(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                throw new Exception("User with this id can not found");
            }
            await _reviewRepository.DeleteAsync(review);
         }
    }
}
