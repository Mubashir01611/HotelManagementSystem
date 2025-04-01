using Application.Features.BookingFeatures.Command;
using Application.Features.BookingFeatures.Query;
using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.Enum;
using HotelAPI.IRepository.Base;
 using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;
using MediatR;
using Microsoft.AspNetCore.Mvc;
 
namespace HotelAPI.Controllers
{

    public class BookingController : BaseController
    {
        private readonly IMediator _mediator;
    

        public BookingController(IMediator mediator)
        {
            _mediator = mediator;
          
        }

        [HttpPost("AddBooking")]
        public async Task<IActionResult> Add(CreateBookingDto bookingDto)
        {
            var command = new CreateBookingCommand(bookingDto);
            var booking = await _mediator.Send(command);
            return Ok(booking);
        }

        [HttpGet("GetBooking")]
        public async Task<IActionResult> Get()
        {
            var query = new GetBookingQuery();
            var bookingdto = await _mediator.Send(query);
            return Ok(bookingdto);
        }

        [HttpPost("BookingDetail")]
        public async Task<IActionResult> GetById(int id)
        {
           var query = new GetByIdBookingQuery(id);
            var detailbooking= await _mediator.Send(query);
            return Ok(detailbooking);
        }

        [HttpPut("UpdateBooking")]
        public async Task<IActionResult> Update(int id, UpdateBookingDto bookingDto)
        {
           var command = new UpdateBookingCommand(bookingDto, id);
            var booking = await _mediator.Send(command);
            return Ok(booking);
        }

        [HttpDelete("DeleteBooking")]
        public async Task<IActionResult> Delete(int id)
        {
           var command = new DeleteBookingCommand(id);
            await _mediator.Send(command);
            return Ok("Booking Deleted Successfully");
        }
    }
}
