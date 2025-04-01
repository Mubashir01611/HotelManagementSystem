using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.DTOs.Complaints;

namespace Application.Interfaces.IServices
{
    public interface IComplaintService
    {
        Task<GetComplaintDto> AddComplaint(CreateComplaintDto complaintDto);
        Task<GetComplaintDto> UpdateComplaint(int id, UpdateComplaintDto complaintDto);
        Task DeleteComplaint(int id);
        Task<GetComplaintDto> GetComplaintById(int id);
        Task<IEnumerable<GetComplaintDto>> GetAllComplaints();
    }
}
