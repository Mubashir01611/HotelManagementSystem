using HotelAPI.DBC;
using HotelAPI.IRepository.Payment;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.Payment
{
    public class PaymentRepository : BaseRepository<Payments>, IPaymentRepository
    {
        public PaymentRepository(DataContext context) : base(context)
        {
        }
    }
}
