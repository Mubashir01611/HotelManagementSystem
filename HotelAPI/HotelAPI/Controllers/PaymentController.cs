using AutoMapper;
using HotelAPI.DTOs.Payment;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.Repository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class PaymentController : BaseController
    {
        private readonly IBaseRepository<Payments> _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public PaymentController(IBaseRepository<Payments> paymentRepository,IBookingRepository bookingRepository, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        [HttpPost("AddPayment")]
        public async Task<IActionResult> Add(CreatePaymentDto paymentDto)
        {
            var booking = await _bookingRepository.GetByIdAsync(paymentDto.BookingID);
            if(booking == null)
            {                
                return NotFound("Booking for this payment can't found!");
            }

            var existingPayments = await _paymentRepository.FindAsync(p => p.BookingID == paymentDto.BookingID);
            if (existingPayments.Any())
            {
                return Conflict("A payment for this booking already exists.");
            }
            var payment =_mapper.Map<Payments>(paymentDto);
            await _paymentRepository.AddAsync(payment);
            return Ok(payment);
        }

        [HttpGet("GetPayment")]
        public async Task<IActionResult> Get()
        {
            var payments = await _paymentRepository.GetAllAsync();
            var paymentDto = _mapper.Map<IEnumerable<GetPaymentDto>>(payments);
            return Ok(paymentDto);
        }

        [HttpPost("PaymentDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment with this id is not Found");
            }
            var paymentDetail = _mapper.Map<GetPaymentDto>(payment);
            return Ok(paymentDetail);
        }

        [HttpPut("UpdatePayment")]
        public async Task<IActionResult> Update(int id, UpdatePaymentDto paymentDto)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment with this id is not Found");
            }
            _mapper.Map(paymentDto, payment);
            await _paymentRepository.UpdateAsync(payment);
            return Ok(payment);
        }


        [HttpDelete("DeletePayment")]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment with this id is not Found");
            }
            await _paymentRepository.DeleteAsync(payment);
            return Ok(payment);
        }
        }
        }
