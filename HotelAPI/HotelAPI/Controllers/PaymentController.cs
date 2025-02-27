using HotelAPI.DTOs.Payment;
using HotelAPI.IRepository.Base;
using HotelAPI.Repository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class PaymentController : BaseController
    {
        private readonly IBaseRepository<Payments> _paymentRepository;

        public PaymentController(IBaseRepository<Payments> paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        [HttpPost("AddPayment")]
        public async Task<IActionResult> Add(CreatePaymentDto paymentDto)
        {
            var payment = new Payments
            {

                PaymentID = paymentDto.ID,
                BookingID = paymentDto.BookingID,
                AmountPaid = paymentDto.AmountPaid,
                PaymentMethod = paymentDto.PaymentMethod,
                Status = paymentDto.Status,

            };
            await _paymentRepository.AddAsync(payment);
            return Ok(payment);
        }

        [HttpGet("GetPayment")]
        public async Task<IActionResult> Get()
        {
            var payments = await _paymentRepository.GetAllAsync();
            return Ok(payments);
        }

        [HttpPost("PaymentDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment with this id is not Found");
            }
            return Ok(payment);
        }

        [HttpPut("UpdatePayment")]
        public async Task<IActionResult> Update(int id, UpdatePaymentDto paymentDto)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound("Payment with this id is not Found");
            }
            payment.AmountPaid = paymentDto.AmountPaid;
            payment.PaymentMethod = paymentDto.PaymentMethod;
            payment.Status = paymentDto.Status;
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
