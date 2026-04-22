using ArchitectNET.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ArchitectNET.Data;

public static class DataServiceExtensions
{
    public static IServiceCollection AddArchitectData(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ArchitectDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISubmissionRepository, SubmissionRepository>();

        return services;
    }
}
