using HotelAPI.DTOs.Complaints;
using HotelAPI.Entities;
using HotelAPI.IRepository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class ComplaintController : BaseController
    {
        private readonly IBaseRepository<Complaints> _complaintRepository;

        public ComplaintController(IBaseRepository<Complaints> complaintRepository)
        {
            _complaintRepository = complaintRepository;
        }

        [HttpPost("AddComplaint")]
        public async Task<IActionResult> Add(CreateComplaintDto complaintDto)
        {
            var complaint = new Complaints
            {
                ComplaintID = complaintDto.ID,
                BookingID = complaintDto.BookingID,
                UserID = complaintDto.UserID,
                ComplaintText = complaintDto.ComplaintText,
                Status = complaintDto.Status,
            };
            await _complaintRepository.AddAsync(complaint);
            return Ok(complaint);
        }

        [HttpGet("GetComplaint")]
        public async Task<IActionResult> Get()
        {
            var complaints = await _complaintRepository.GetAllAsync();
            return Ok(complaints);
        }

        [HttpPost("ComplaintDetail")]
        public async Task<IActionResult> GetById(int id)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                return NotFound("Complaint with this id is not Found");
            }
            return Ok(complaint);
        }

        [HttpPut("UpdateComplaint")]
        public async Task<IActionResult> Update(int id, UpdateComplaintDto complaintDto)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                return NotFound("Complaint with this id is not Found");
            }
            complaint.ComplaintID = complaintDto.ComplaintID;
            complaint.ComplaintText = complaintDto.ComplaintText;
            complaint.UserID = complaintDto.UserID;
            complaint.BookingID = complaintDto.BookingID;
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
