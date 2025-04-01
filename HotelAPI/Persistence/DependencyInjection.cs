
using Application.Interfaces.IServices;
using HotelAPI.DBC;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Complaint;
using HotelAPI.IRepository.Employee;
using HotelAPI.IRepository.Review;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;
using HotelAPI.Mapper;
using HotelAPI.Repository.Base;
using HotelAPI.Repository.Booking;
using HotelAPI.Repository.Complaint;
using HotelAPI.Repository.Employee;
using HotelAPI.Repository.Review;
using HotelAPI.Repository.Room;
using HotelAPI.Repository.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Services;

namespace Persistence
{
    public static class DependencyInjection
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddAutoMapper(typeof(ObjectMapper));
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBookingService, BookingService>();
             services.AddDbContext<DataContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            //{
            //    options.UseSqlServer("Server=DESKTOP-9IAFJEN\\MSSQLSERVER01; Database=FYP; Trusted_Connection=True;TrustServerCertificate=Yes;");
            //});
        }
    }
}
