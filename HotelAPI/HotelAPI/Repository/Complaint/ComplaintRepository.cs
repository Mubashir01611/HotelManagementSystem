using HotelAPI.DBC;
using HotelAPI.Entities;
using HotelAPI.IRepository.Complaint;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.Complaint
{
    public class ComplaintRepository : BaseRepository<Complaints>, IComplaintRepository
    {
        public ComplaintRepository(DataContext context) : base(context)
        {
        }
    }
    
}
