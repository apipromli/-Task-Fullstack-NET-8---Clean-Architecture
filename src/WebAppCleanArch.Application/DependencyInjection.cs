using Microsoft.Extensions.DependencyInjection;
using WebAppCleanArch.Application.Students;

namespace WebAppCleanArch.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<StudentService>();
        return services;
    }
}
