using Application.Features.PaymentFeatures.Command;
using Application.Features.PaymentFeatures.Query;
using AutoMapper;
using HotelAPI.DTOs.Payment;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.Repository.Base;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    [Authorize(Roles = "Admin")]
    public class PaymentController : BaseController
    {
        private readonly IMediator _mediator;

        public PaymentController(IMediator mediator )
        {
            _mediator = mediator;
           
        }

        [HttpPost("AddPayment")]
        public async Task<IActionResult> Add(CreatePaymentDto paymentDto)
        {
            var command = new CreatePaymentCommand(paymentDto); 
          
            var payment = await _mediator.Send(command);
            return Ok(payment);
        }

        [HttpGet("GetPayment")]
        public async Task<IActionResult> Get()
        {
            var query = new GetAllPaymentsQuery();
            var paymentDto = await _mediator.Send(query);
            return Ok(paymentDto);
        }

        [HttpPost("PaymentDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetPaymentByIdQuery(id);
            
            var paymentDetail = await _mediator.Send(query);
            return Ok(paymentDetail);
        }

        [HttpPut("UpdatePayment")]
        public async Task<IActionResult> Update(int id, UpdatePaymentDto paymentDto)
        {
            var command =new UpdatePaymentCommand(paymentDto, id);
            
            await _mediator.Send(command);
            return Ok("Payment Updated Successfully");
        }


        [HttpDelete("DeletePayment")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeletePaymentCommand(id);
            await _mediator.Send(command);
            return Ok("Payment Deleted Successfully");
        }
        }
        }
