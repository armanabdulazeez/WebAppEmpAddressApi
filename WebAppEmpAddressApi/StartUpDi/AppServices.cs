using System.Runtime.CompilerServices;
using WebAppEmpAddressApi.Domain.Repositories;
using WebAppEmpAddressApi.Domain.Services;
using WebAppEmpAddressApi.Services.RepServices;

namespace WebAppEmpAddressApi.StartUpDi
{
    public static class AppServices
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeAddressService, EmployeeAddressService>();

            return services;
        }
    }
}
