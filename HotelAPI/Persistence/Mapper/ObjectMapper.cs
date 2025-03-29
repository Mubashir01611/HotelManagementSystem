using AutoMapper;
using HotelAPI.DTOs.Booking;
using HotelAPI.DTOs.Complaints;
using HotelAPI.DTOs.Employee;
using HotelAPI.DTOs.Payment;
using HotelAPI.DTOs.Reviews;
using HotelAPI.DTOs.Room;
using HotelAPI.DTOs.User;
using HotelAPI.Entities;
using HotelAPI.Interfaces;

namespace HotelAPI.Mapper
{
    public class ObjectMapper : Profile, IObjectMapper
    {
        private readonly IMapper _mapper;

        public ObjectMapper(IMapper mapper)
        {
          
            _mapper = mapper;

            // Define mapping configurations
           //users
            CreateMap<CreateUserDto, Users>();
            CreateMap<GetUserDto, Users>().ReverseMap();
            CreateMap<UpdateUserDto, Users>().ReverseMap();

            //bookings
            CreateMap<CreateBookingDto, Bookings>();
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

        // Users
        public Users Map(CreateUserDto dto) => _mapper.Map<Users>(dto);
        public Users Map(UpdateUserDto dto, Users entity) => _mapper.Map(dto, entity);
        public GetUserDto Map(Users entity) => _mapper.Map<GetUserDto>(entity);

        // Bookings
        public Bookings Map(CreateBookingDto dto) => _mapper.Map<Bookings>(dto);
        public Bookings Map(UpdateBookingDto dto, Bookings entity) => _mapper.Map(dto, entity);
        public GetBookingDto Map(Bookings entity) => _mapper.Map<GetBookingDto>(entity);

        // Rooms
        public Rooms Map(CreateRoomDto dto) => _mapper.Map<Rooms>(dto);
        public Rooms Map(UpdateRoomDto dto, Rooms entity) => _mapper.Map(dto, entity);
        public GetRoomDto Map(Rooms entity) => _mapper.Map<GetRoomDto>(entity);

        // Complaints
        public Complaints Map(CreateComplaintDto dto) => _mapper.Map<Complaints>(dto);
        public Complaints Map(UpdateComplaintDto dto, Complaints entity) => _mapper.Map(dto, entity);
        public GetComplaintDto Map(Complaints entity) => _mapper.Map<GetComplaintDto>(entity);

        // Reviews
        public Reviews Map(CreateReviewsDto dto) => _mapper.Map<Reviews>(dto);
        public Reviews Map(UpdateReviewDto dto, Reviews entity) => _mapper.Map(dto, entity);
        public GetReviewDto Map(Reviews entity) => _mapper.Map<GetReviewDto>(entity);

        // Payments
        public Payments Map(CreatePaymentDto dto) => _mapper.Map<Payments>(dto);
        public Payments Map(UpdatePaymentDto dto, Payments entity) => _mapper.Map(dto, entity);
        public GetPaymentDto Map(Payments entity) => _mapper.Map<GetPaymentDto>(entity);

        // Employees
        public Employees Map(CreateEmployeeDto dto) => _mapper.Map<Employees>(dto);
        public Employees Map(UpdateEmployeeDto dto, Employees entity) => _mapper.Map(dto, entity);
        public GetEmployeesDto Map(Employees entity) => _mapper.Map<GetEmployeesDto>(entity);
    }
    
}



