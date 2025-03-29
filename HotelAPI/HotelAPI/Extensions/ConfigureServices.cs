using System.Text.Json.Serialization;
using Application;
using Persistence;

namespace HotelAPI.Extensions
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers()
  .AddJsonOptions(options =>
  {
      options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
  });
            services.AddApplication();
            services.AddPersistence(configuration);
            return services;
        }
    }
}
