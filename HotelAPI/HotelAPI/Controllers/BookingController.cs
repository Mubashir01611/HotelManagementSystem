using System.Reflection.Metadata.Ecma335;
using Application.Features.BookingFeatures.Command;
using Application.Features.BookingFeatures.Query;
using Application.Interfaces.IServices;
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
        [Authorize(Roles = "Customer,Admin")]
        [HttpPost("AddBooking")]
        public async Task<IActionResult> Add(CreateBookingDto bookingDto)
        {
            var command = new CreateBookingCommand(bookingDto);
            var booking = await _mediator.Send(command);
            return Ok(booking);
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("GetBooking")]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetBookingQuery();
            var bookingdto = await _mediator.Send(query);
            if(bookingdto!=null && bookingdto.Count()!= 0)
            {
            return Ok(bookingdto);

            }
            return NotFound("No Bookings Are available");
        }
        [AllowAnonymous]
        [HttpGet("GetBookingByName")]
        public async Task<IActionResult> GetBookingByName([FromQuery] string name)
        {       //only for this action i am using service in the condtroller else the mediator is doing the job.
            var bookings = await _bookingService.GetBookingByName(name);
            if (bookings != null)
            {
                return Ok(bookings);
            }
            return NotFound("bookings with this name not found");
        }
        [Authorize(Roles = "Customer,Admin")]
        [HttpGet("BookingDetail/{bookingID}")]
        public async Task<IActionResult> GetById(int bookingID)
        {
            var query = new GetByIdBookingQuery(bookingID);
            var detailbooking = await _mediator.Send(query);
            return Ok(detailbooking);
        }
        [Authorize(Roles = "Customer,Admin")]
        [HttpPut("UpdateBooking/{updateBookingId}")]
        public async Task<IActionResult> Update(int updateBookingId, UpdateBookingDto updateBookingDto)
        {
            var command = new UpdateBookingCommand(updateBookingDto, updateBookingId);
            var booking = await _mediator.Send(command);
            return Ok(booking);
        }
        [Authorize(Roles = "Customer,Admin")]
        [HttpDelete("DeleteBooking/{bookingIntegerId}")]
        public async Task<IActionResult> Delete(int bookingIntegerId)
        {
            var command = new DeleteBookingCommand(bookingIntegerId);
            await _mediator.Send(command);
            return Ok("Booking Deleted Successfully");
        }
    }
}
