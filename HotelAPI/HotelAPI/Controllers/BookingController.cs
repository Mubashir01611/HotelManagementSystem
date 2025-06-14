using Application.DTOs.Booking;
using Application.Features.BookingFeatures.Command;
using Application.Features.BookingFeatures.Query;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Booking;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class BookingController : BaseController
    {
        private readonly IBookingService _bookingService;
        private readonly IMediator _mediator;


        public BookingController(IMediator mediator, IBookingService bookingService)
        {
            _bookingService = bookingService;
            _mediator = mediator;

        }
        [HttpPost("newBooking")]
        public async Task<IActionResult> NewBooking(HotelBookingRequestDto bookingDto)
        {
            var command = new CreateHotelBookingCommand(bookingDto);
            var booking = await _mediator.Send(command);
            return Ok(booking);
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
        [AllowAnonymous]
        [HttpGet("GetBookingByName")]
        public async Task<IActionResult> GetBookingByName([FromQuery] string name)
        {
            var bookings = await _bookingService.GetBookingByName(name);
            if (bookings != null)
            {
                return Ok(bookings);
            }
            return NotFound("bookings with this name not found");
        }
        [HttpPost("BookingDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetByIdBookingQuery(id);
            var detailbooking = await _mediator.Send(query);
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
