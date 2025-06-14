using Application.DTOs.Booking;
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
    public class ObjectMapper : Profile
    {
 
        public ObjectMapper( )
        {
          
           

            // Define mapping configurations
           //users
            CreateMap<CreateUserDto, Users>();
            CreateMap<GetUserDto, Users>().ReverseMap();
            CreateMap<UpdateUserDto, Users>().ReverseMap();

            //bookings
            CreateMap<CreateBookingDto, Bookings>();
            CreateMap<HotelBookingRequestDto, Bookings>();

            CreateMap<GetBookingDto, Bookings>().ReverseMap();
            CreateMap<UpdateBookingDto, Bookings>().ReverseMap();

            //rooms
            CreateMap<CreateRoomDto, Rooms>();
            CreateMap<GetRoomDto, Rooms>().ReverseMap();
            CreateMap<UpdateRoomDto, Rooms>().ReverseMap();

            //complaints
            CreateMap<CreateComplaintDto, Complaints>();
            CreateMap<GetComplaintDto, Complaints>().ReverseMap();
            CreateMap<UpdateComplaintDto, Complaints>().ReverseMap();

            //reviews
            CreateMap<CreateReviewsDto, Reviews>();
            CreateMap<GetReviewDto, Reviews>().ReverseMap();
            CreateMap<UpdateReviewDto, Reviews>().ReverseMap();

            //payments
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



