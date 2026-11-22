
using Application.Exceptions;
using Application.Interfaces.IServices;
using AutoMapper;
using HotelAPI.DTOs.Complaints;
using HotelAPI.Entities;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.User;

namespace Persistence.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly IBaseRepository<Complaints> _complaintRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public ComplaintService(IBaseRepository<Complaints> complaintRepository, IUserRepository userRepository, IBookingRepository bookingRepository, IMapper mapper)
        {
            _complaintRepository = complaintRepository;
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<GetComplaintDto> AddComplaint(CreateComplaintDto complaintDto)
        {
            var user = await _userRepository.GetByIdAsync(complaintDto.UserID);
            if (user == null)
            {
                throw new NotFoundException("User with this ID does not exist.");

            }

            var booking = await _bookingRepository.GetByIdAsync(complaintDto.BookingID);
            if (booking == null || booking.UserID != complaintDto.UserID)
            {
                throw new NotFoundException("Booking for this user not found");
            }


            var complaint = _mapper.Map<Complaints>(complaintDto);
            await _complaintRepository.AddAsync(complaint);
            var complaintResult = _mapper.Map<GetComplaintDto>(complaint);
            return  (complaintResult);
        }

         public async Task<IEnumerable<GetComplaintDto>> GetAllComplaints()
        {
            var complaints = await _complaintRepository.GetAllAsync();
            var complaintDto = _mapper.Map<IEnumerable<GetComplaintDto>>(complaints);
            return  (complaintDto);
        }

         public async Task<GetComplaintDto> GetComplaintById(int id)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                throw new Exception("Complaint with this id is not Found");
            }

            var complaintDetail = _mapper.Map<GetComplaintDto>(complaint);
            return  (complaintDetail);
        }

         public async Task<GetComplaintDto> UpdateComplaint(int id, UpdateComplaintDto complaintDto)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                throw new Exception("Complaint with this id is not Found");
            }
            // Ensure the primary key is not modified
            complaint.UserID = complaintDto.UserID;
            complaint.BookingID = complaintDto.BookingID ?? complaint.BookingID;
            complaint.ComplaintText = complaintDto.ComplaintText;
            complaint.Status = complaintDto.Status;
            await _complaintRepository.UpdateAsync(complaint);
            var complaintResult = _mapper.Map<GetComplaintDto>(complaint);
            return  (complaintResult);
        }

         public async Task  DeleteComplaint(int id)
        {
            var complaint = await _complaintRepository.GetByIdAsync(id);
            if (complaint == null)
            {
                throw new Exception("Complaint with this id is not Found");
            }
            await _complaintRepository.DeleteAsync(complaint);
           
        }
    }
}
