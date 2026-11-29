using Microsoft.Extensions.DependencyInjection;
using MissingPersons.BLL.Services;
using MissingPersons.BLL.Validators;

namespace MissingPersons.BLL;

public static class DependencyInjection {
    public static IServiceCollection AddBLL(this IServiceCollection services) {
        // services.AddScoped<IReportRepository, ReportRepository>();
        // services.AddScoped<IReportService, ReportService>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);
        // Repositories
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IReportFlagRepository, ReportFlagRepository>();
        services.AddScoped<IUserRepository, UserRepository>();


        // Services
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IReportFlagService, ReportFlagService>();
        services.AddScoped<IUserService, UserService>();


        // Validators
        services.AddValidatorsFromAssemblyContaining<CreateReportDtoValidator>();

        return services;
    }
}