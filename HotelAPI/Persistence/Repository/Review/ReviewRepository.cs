using HotelAPI.DBC;
using HotelAPI.IRepository.Review;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.Review
{
    public class ReviewRepository : BaseRepository<Reviews>, IReviewRepository
    {
        public ReviewRepository(DataContext context) : base(context)
        { }
    }
}
