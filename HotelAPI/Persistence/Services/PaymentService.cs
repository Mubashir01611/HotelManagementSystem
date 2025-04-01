using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Payment;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Payment;
using HotelAPI.IRepository.Room;

namespace Persistence.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IPaymentRepository _paymentRepository;
         private readonly IMapper _mapper;

        public PaymentService(IMapper mapper , IPaymentRepository paymentRepository,IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }
        public async Task<GetPaymentDto> AddPayment(CreatePaymentDto paymentDto)
        {
            var booking = await _bookingRepository.GetByIdAsync(paymentDto.BookingID);
            if (booking == null) throw new Exception("Booking for this payment can't found!"); 

            var existingPayments = await _paymentRepository.FindAsync (p => p.BookingID == paymentDto.BookingID);
            if (existingPayments.Any()) throw new Exception("A payment for this booking already exists.");
            //is there a better way to check if a payment for a booking already exists? like by status?
            var payment = _mapper.Map<Payments>(paymentDto);
            await _paymentRepository.AddAsync(payment);

            var paymentResult = _mapper.Map<GetPaymentDto>(payment);
            return  paymentResult;
        }

         public async Task<IEnumerable<GetPaymentDto>> GetAllPayments()
        {
            var payments = await _paymentRepository.GetAllAsync();
            var paymentDto = _mapper.Map<IEnumerable<GetPaymentDto>>(payments);
            return  paymentDto;
        }

         public async Task<GetPaymentDto> GetPaymentById(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)  throw new Exception("Payment with this id is not Found");
            
            var paymentDetail = _mapper.Map<GetPaymentDto>(payment);
            return  paymentDetail;
        }

         public async Task<GetPaymentDto> UpdatePayment(int id, UpdatePaymentDto paymentDto)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null) throw new Exception("Payment with this id is not Found");
            
            _mapper.Map(paymentDto, payment);
            await _paymentRepository.UpdateAsync(payment);
            var paymentResult = _mapper.Map<GetPaymentDto>(payment);
            return paymentResult;
        }


        public async Task DeletePayment(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)throw new Exception("Payment with this id is not Found");
            
            await _paymentRepository.DeleteAsync(payment); 
        }
    }
}
