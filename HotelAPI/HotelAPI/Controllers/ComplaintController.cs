using Application.Features.ComplaintFeatures.Command;
using Application.Features.ComplaintFeatures.Query;
using AutoMapper;
using HotelAPI.DTOs.Complaints;
using HotelAPI.Entities;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.User;
using MediatR;
using HotelAPI.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{

    public class ComplaintController : BaseController
    {
        private readonly IMediator _mediator;
       

        public ComplaintController(IMediator mediator)
        {
            _mediator = mediator;
          
        }

        [HttpPost("AddComplaint")]
        public async Task<IActionResult> Add(CreateComplaintDto complaintDto)
        {
            complaintDto.UserID = CurrentUserId;
            complaintDto.Status = ComplaintStatus.pending;
           var command = new CreateComplaintCommand(complaintDto);
            var complaint = await _mediator.Send(command);
            return Ok(complaint);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetComplaint")]
        public async Task<IActionResult> Get()
        {
            var query =new GetAllComplaintsQuery();
            var complaintDto = await _mediator.Send(query);
            return Ok(complaintDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("ComplaintDetail")]
        public async Task<IActionResult> GetById(int id)
        {
             var query = new GetComplaintByIdQuery(id);
            var complaintDetail = await _mediator.Send(query);
            return Ok(complaintDetail);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateComplaint")]
        public async Task<IActionResult> Update(int id, UpdateComplaintDto complaintDto)
        {
            var command = new UpdateComplaintCommand(complaintDto,id);
            var complaint = await _mediator.Send(command);
            return Ok(complaint);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteComplaint")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteComplaintCommand(id);
                        await _mediator.Send(command);
            return Ok("Complaint Deleted Successfully");
        }
    }
}
