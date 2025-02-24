using HotelAPI.DBC;
using HotelAPI.IRepository.User;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.User
{
    public class UserRepository : BaseRepository<Users>, IUserRepository
    {
        public UserRepository(DataContext context) : base(context)
        { }
    }
}
