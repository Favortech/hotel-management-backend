using HotelManagementApplication;
using HotelManagementInfrastructure;

namespace HotelManagementAPI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services) 
        {
            services.AddApplicationDI()
                .AddInfrastructureDI();

            return services;
        }
    }
}
