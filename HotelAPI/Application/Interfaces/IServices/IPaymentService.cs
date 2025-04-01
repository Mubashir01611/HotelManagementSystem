using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.DTOs.Payment;

namespace Application.Interfaces.IServices
{
    public interface IPaymentService
    {
        Task<GetPaymentDto> AddPayment(CreatePaymentDto paymentDto);
        Task<IEnumerable<GetPaymentDto>> GetAllPayments();
        Task<GetPaymentDto> GetPaymentById(int id);
        Task<GetPaymentDto> UpdatePayment(int id, UpdatePaymentDto paymentDto);
        Task DeletePayment(int id);
    }
}
