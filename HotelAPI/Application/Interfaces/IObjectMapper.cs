using HotelAPI.DTOs.Booking;
using HotelAPI.DTOs.Complaints;
using HotelAPI.DTOs.Employee;
using HotelAPI.DTOs.Payment;
using HotelAPI.DTOs.Reviews;
using HotelAPI.DTOs.Room;
using HotelAPI.DTOs.User;
using HotelAPI.Entities;

namespace HotelAPI.Interfaces
{
    public interface IObjectMapper
    {
        // Users
        Users Map(CreateUserDto dto);
        Users Map(UpdateUserDto dto, Users entity);
        GetUserDto Map(Users entity);

        // Bookings
        Bookings Map(CreateBookingDto dto);
        Bookings Map(UpdateBookingDto dto, Bookings entity);
        GetBookingDto Map(Bookings entity);

        // Rooms
        Rooms Map(CreateRoomDto dto);
        Rooms Map(UpdateRoomDto dto, Rooms entity);
        GetRoomDto Map(Rooms entity);

        // Complaints
        Complaints Map(CreateComplaintDto dto);
        Complaints Map(UpdateComplaintDto dto, Complaints entity);
        GetComplaintDto Map(Complaints entity);

        // Reviews
        Reviews Map(CreateReviewsDto dto);
        Reviews Map(UpdateReviewDto dto, Reviews entity);
        GetReviewDto Map(Reviews entity);

        // Payments
        Payments Map(CreatePaymentDto dto);
        Payments Map(UpdatePaymentDto dto, Payments entity);
        GetPaymentDto Map(Payments entity);

        // Employees
        Employees Map(CreateEmployeeDto dto);
        Employees Map(UpdateEmployeeDto dto, Employees entity);
        GetEmployeesDto Map(Employees entity);
    }
}



