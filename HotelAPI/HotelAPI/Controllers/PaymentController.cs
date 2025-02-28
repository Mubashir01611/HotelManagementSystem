using AutoMapper;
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
        private readonly IMapper _mapper;

        public PaymentController(IBaseRepository<Payments> paymentRepository,IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        [HttpPost("AddPayment")]
        public async Task<IActionResult> Add(CreatePaymentDto paymentDto)
        {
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
