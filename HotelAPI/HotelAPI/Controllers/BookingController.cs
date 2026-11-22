using Application.Features.BookingFeatures.Command;
using Application.Features.BookingFeatures.Query;
using Application.DTOs.Booking;
using HotelAPI.DTOs.Booking;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
            var command = new CreateBookingCommand(bookingDto, CurrentUserId);
            var booking = await _mediator.Send(command);
            return Ok(booking);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetBooking")]
        public async Task<IActionResult> GetAll()
        {
            var bookingdto = await _mediator.Send(new GetBookingQuery());
            return Ok(bookingdto);
        }

        [HttpGet("MyBookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var bookings = await _mediator.Send(new GetMyBookingsQuery(CurrentUserId));
            return Ok(bookings);
        }

        [HttpGet("BookingDetail/{bookingID}")]
        public async Task<IActionResult> GetById(int bookingID)
        {
            var query = new GetByIdBookingQuery(bookingID, CurrentUserId, IsAdmin);
            var detailbooking = await _mediator.Send(query);
            return Ok(detailbooking);
        }

        [HttpPut("UpdateBooking/{updateBookingId}")]
        public async Task<IActionResult> Update(int updateBookingId, UpdateBookingDto updateBookingDto)
        {
            var command = new UpdateBookingCommand(updateBookingDto, updateBookingId, CurrentUserId, IsAdmin);
            var booking = await _mediator.Send(command);
            return Ok(booking);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateStatus/{bookingId}")]
        public async Task<IActionResult> UpdateStatus(int bookingId, UpdateBookingStatusDto dto)
        {
            var booking = await _mediator.Send(new UpdateBookingStatusCommand(bookingId, dto.Status));
            return Ok(booking);
        }

        [HttpDelete("DeleteBooking/{bookingIntegerId}")]
        public async Task<IActionResult> Delete(int bookingIntegerId)
        {
            await _mediator.Send(new DeleteBookingCommand(bookingIntegerId, CurrentUserId, IsAdmin));
            return Ok("Deleted");
        }
    }
}
