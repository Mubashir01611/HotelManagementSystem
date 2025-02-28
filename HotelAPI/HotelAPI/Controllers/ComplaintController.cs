using AutoMapper;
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
        private readonly IMapper _mapper;

        public ComplaintController(IBaseRepository<Complaints> complaintRepository,IMapper mapper)
        {
            _complaintRepository = complaintRepository;
            _mapper = mapper;
        }

        [HttpPost("AddComplaint")]
        public async Task<IActionResult> Add(CreateComplaintDto complaintDto)
        {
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
            _mapper.Map(complaintDto, complaint);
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
