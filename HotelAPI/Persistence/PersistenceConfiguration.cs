
using Application.Interfaces;
using Application.Interfaces.IBackgroundService;
using Application.Interfaces.IServices;
using HotelAPI.DBC;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Complaint;
using HotelAPI.IRepository.Employee;
using HotelAPI.IRepository.Payment;
using HotelAPI.IRepository.Review;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;
using HotelAPI.Mapper;
using HotelAPI.Repository.Base;
using HotelAPI.Repository.Booking;
using HotelAPI.Repository.Complaint;
using HotelAPI.Repository.Employee;
using HotelAPI.Repository.Payment;
using HotelAPI.Repository.Review;
using HotelAPI.Repository.Room;
using HotelAPI.Repository.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Services;

namespace Persistence
{
    public static class PersistenceConfiguration
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {

            //Repositories
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
                
            //AutoMapper
            services.AddAutoMapper(config =>
            {
                config.AddProfile<ObjectMapper>();
            });

            //Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IComplaintService, ComplaintService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<ITokenService, TokenService>();

            //EmailService
            services.AddScoped<IEmailService, EmailService>();

            //BackgroundJobService
            services.AddScoped<IBackgroundJobService, BackgroundJobService>();

            //DbContext
            services.AddDbContext<DataContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
           
        }
    }
}
