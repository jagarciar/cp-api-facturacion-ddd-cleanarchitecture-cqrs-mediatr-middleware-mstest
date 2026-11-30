using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infraestructure.Persistence;

namespace TaskManagement.Infraestructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<TaskDbContext>(options =>
                options.UseInMemoryDatabase("TasksInMemoryDB")); // Replace with your actual connection string
            services.AddScoped<ITaskRepository, TaskRepository>();
            return services;
        }
    }
}
