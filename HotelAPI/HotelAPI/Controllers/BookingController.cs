using HotelAPI.DTOs.Booking;
using HotelAPI.IRepository.Base;
using HotelAPI.Repository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace HotelAPI.Controllers
{

    public class BookingController : BaseController
    {
        private readonly IBaseRepository<Bookings> _bookingRepository;

        public BookingController(IBaseRepository<Bookings> bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        [HttpPost("AddBooking")]
        public async Task<IActionResult> Add(CreateBookingDto bookingDto)
        {
            var booking = new Bookings
            {
                BookingID = bookingDto.ID,
                CheckInDate = bookingDto.CheckInDate,
                CheckOutDate = bookingDto.CheckOutDate,
                RoomID = bookingDto.RoomID,
                UserID = bookingDto.UserID,
                Status = bookingDto.Status,
                TotalAmount = bookingDto.TotalAmount, 
                
            };
            await _bookingRepository.AddAsync(booking);
            return Ok(booking);
        }

        [HttpGet("GetBooking")]
        public async Task<IActionResult> Get()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            return Ok(bookings);
        }

        [HttpPost("BookingDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound("Booking with this id is not Found");
            }
            return Ok(booking);
        }

        [HttpPut("UpdateBooking")]
        public async Task<IActionResult> Update(int id, UpdateBookingDto bookingDto)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound("Booking with this id is not Found");
            }
            booking.CheckInDate = bookingDto.CheckInDate;
            booking.CheckOutDate = bookingDto.CheckOutDate;
            booking.RoomID = bookingDto.RoomID;
            booking.UserID = bookingDto.UserID;
            booking.Status = bookingDto.Status;
            booking.TotalAmount = bookingDto.TotalAmount;
            await _bookingRepository.UpdateAsync(booking);
            return Ok(booking);
        }

        [HttpDelete("DeleteBooking")]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound("Booking with this id is not Found");
            }
            await _bookingRepository.DeleteAsync(booking);
            return Ok("Booking Deleted Successfully");
        }
    }
}
