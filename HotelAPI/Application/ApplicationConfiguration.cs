 
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ApplicationConfiguration
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(typeof(ApplicationConfiguration).Assembly); 
        }
    }
}
