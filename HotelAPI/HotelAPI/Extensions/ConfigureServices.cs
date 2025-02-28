using AutoMapper.Internal.Mappers;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Complaint;
using HotelAPI.IRepository.Employee;
using HotelAPI.IRepository.Payment;
using HotelAPI.IRepository.Review;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;
using HotelAPI.Repository.Base;
using HotelAPI.Repository.Booking;
using HotelAPI.Repository.Complaint;
using HotelAPI.Repository.Employee;
using HotelAPI.Repository.Payment;
using HotelAPI.Repository.Review;
using HotelAPI.Repository.Room;
using HotelAPI.Repository.User;

namespace HotelAPI.Extensions
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {

            //mapper
            services.AddAutoMapper(typeof(Mapper.ObjectMapper));

            //Repositories
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
           services.AddScoped<IBookingRepository, BookingRepository>();
           services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
