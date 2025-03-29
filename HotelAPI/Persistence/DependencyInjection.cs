using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper.Internal.Mappers;
using HotelAPI.DBC;
using HotelAPI.IRepository.Base;
using HotelAPI.Mapper;
using HotelAPI.Repository.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence
{
    public static class DependencyInjection
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddAutoMapper(typeof(ObjectMapper));
             services.AddDbContext<DataContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            //{
            //    options.UseSqlServer("Server=DESKTOP-9IAFJEN\\MSSQLSERVER01; Database=FYP; Trusted_Connection=True;TrustServerCertificate=Yes;");
            //});
        }
    }
}
