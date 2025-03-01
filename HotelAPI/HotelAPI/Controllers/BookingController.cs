using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.User;
using HotelAPI.Repository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace HotelAPI.Controllers
{

    public class BookingController : BaseController
    {
        private readonly IBaseRepository<Bookings> _bookingRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public BookingController(IBaseRepository<Bookings> bookingRepository,IUserRepository userRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
            _userRepository = userRepository;
        }

        [HttpPost("AddBooking")]
        public async Task<IActionResult> Add(CreateBookingDto bookingDto)
        {
            // Check if the user exists
            var user = await _userRepository.GetByIdAsync(bookingDto.UserID);
            if (user == null)
            {
                return NotFound("User with this ID does not exist.");
            }
            var booking = _mapper.Map<Bookings>(bookingDto);
            await _bookingRepository.AddAsync(booking);
            return Ok(booking);
        }

        [HttpGet("GetBooking")]
        public async Task<IActionResult> Get()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            var bookingdto = _mapper.Map<IEnumerable<GetBookingDto>>(bookings);
            return Ok(bookingdto);
        }

        [HttpPost("BookingDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound("Booking with this id is not Found");
            }
            var detailbooking= _mapper.Map<GetBookingDto>(booking);
            return Ok(detailbooking);
        }

        [HttpPut("UpdateBooking")]
        public async Task<IActionResult> Update(int id, UpdateBookingDto bookingDto)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound("Booking with this id is not Found");
            }
            _mapper.Map(bookingDto,booking);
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
