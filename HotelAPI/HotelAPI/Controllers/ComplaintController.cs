using AutoMapper;
using HotelAPI.DTOs.Complaints;
using HotelAPI.Entities;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class ComplaintController : BaseController
    {
        private readonly IBaseRepository<Complaints> _complaintRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public ComplaintController(IBaseRepository<Complaints> complaintRepository, IUserRepository userRepository, IBookingRepository bookingRepository ,IMapper mapper)
        {
            _complaintRepository = complaintRepository;
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        [HttpPost("AddComplaint")]
        public async Task<IActionResult> Add(CreateComplaintDto complaintDto)
        {
            var user = await _userRepository.GetByIdAsync(complaintDto.UserID);
            if(user == null)
            {
                return NotFound("User with this ID does not exist.");

            }

            var booking = await _bookingRepository.GetByIdAsync(complaintDto.BookingID);
            if (booking == null)
            {
                return NotFound("Booking for this user not found");
            }


            var complaint = _mapper.Map<Complaints>(complaintDto);  
            await _complaintRepository.AddAsync(complaint);
            return Ok(complaint);
        }

        [HttpGet("GetComplaint")]
        public async Task<IActionResult> Get()
        {
            var complaints = await _complaintRepository.GetAllAsync();
            var complaintDto = _mapper.Map<IEnumerable<GetComplaintDto>>(complaints);
            return Ok(complaintDto);
        }

        [HttpPost("ComplaintDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                return NotFound("Complaint with this id is not Found");
            }

            var complaintDetail = _mapper.Map<GetComplaintDto>(complaint);
            return Ok(complaintDetail);
        }

        [HttpPut("UpdateComplaint")]
        public async Task<IActionResult> Update(int id, UpdateComplaintDto complaintDto)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                return NotFound("Complaint with this id is not Found");
            }
            // Ensure the primary key is not modified
            complaint.UserID = complaintDto.UserID;
            complaint.BookingID = complaintDto.BookingID ?? complaint.BookingID;
            complaint.ComplaintText = complaintDto.ComplaintText;
            complaint.Status = complaintDto.Status;
            await _complaintRepository.UpdateAsync(complaint);
            return Ok(complaint);
        }

        [HttpDelete("DeleteComplaint")]
        public async Task<IActionResult> Delete(int id)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                return NotFound("Complaint with this id is not Found");
            }
            await _complaintRepository.DeleteAsync(complaint);
            return Ok(complaint);
        }
    }
}
