using HotelManagementDomain.Interfaces;
using HotelManagementInfrastructure.Data;
using HotelManagementInfrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelManagementInfrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<HotelDbContext>(options => 
            options.UseSqlServer("Server=(local);Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=true;MultipleActiveResultSets=true")
            );
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IRoomCategoryRepository, RoomCategoryRepository>();
            services.AddScoped<IStaffRepository, StaffRepository>();
            return services;
        }
    }
}
