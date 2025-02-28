using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.DTOs.Complaints;
using HotelAPI.DTOs.Employee;
using HotelAPI.DTOs.Payment;
using HotelAPI.DTOs.Reviews;
using HotelAPI.DTOs.Room;
using HotelAPI.DTOs.User;
using HotelAPI.Entities;

namespace HotelAPI.Mapper
{
    public class ObjectMapper: Profile
    {
        public ObjectMapper()
        {
            //Users
            CreateMap<CreateUserDto, Users>();
            CreateMap<GetUserDto, Users>().ReverseMap();
            CreateMap<UpdateUserDto, Users>().ReverseMap();

            //Bookings
            CreateMap<CreateBookingDto, Bookings>();
            CreateMap<GetBookingDto, Bookings>().ReverseMap();
            CreateMap<UpdateBookingDto, Bookings>().ReverseMap();

            //Rooms
            CreateMap<CreateRoomDto, Rooms>();
            CreateMap<GetRoomDto, Rooms>().ReverseMap();
            CreateMap<UpdateRoomDto, Rooms>().ReverseMap();

            //Complaints
            CreateMap<CreateComplaintDto, Complaints>();
            CreateMap<GetComplaintDto, Complaints>().ReverseMap();
            CreateMap<UpdateComplaintDto, Complaints>().ReverseMap();

            //Reviews
            CreateMap<CreateReviewsDto, Reviews>();
            CreateMap<GetReviewDto, Reviews>().ReverseMap();
            CreateMap<UpdateReviewDto, Reviews>().ReverseMap();

            //Payments
            CreateMap<CreatePaymentDto, Payments>();
            CreateMap<GetPaymentDto, Payments>().ReverseMap();
            CreateMap<UpdatePaymentDto, Payments>().ReverseMap();

            //employees
            CreateMap<CreateEmployeeDto, Employees>();
            CreateMap<GetEmployeesDto, Employees>().ReverseMap();
            CreateMap<UpdateEmployeeDto, Employees>().ReverseMap();
        }
    }
}
