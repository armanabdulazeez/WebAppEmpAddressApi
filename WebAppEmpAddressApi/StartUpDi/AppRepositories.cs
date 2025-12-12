using WebAppEmpAddressApi.Data.Repositories;
using WebAppEmpAddressApi.Domain.Repositories;

namespace WebAppEmpAddressApi.StartUpDi
{
    public static class AppRepositories
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeAddressRepository, EmployeeAddressRepository>();

            return services;
        }
    }
}
