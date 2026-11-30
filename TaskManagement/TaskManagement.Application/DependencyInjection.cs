
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Mappings;

namespace TaskManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddAutoMapper(cfg => { }, typeof(TaskProfile));
            return services;
        }
    }
}
