using Microsoft.Extensions.DependencyInjection;
using MissingPersons.BLL.Services;
using MissingPersons.BLL.Validators;

namespace MissingPersons.BLL;

public static class DependencyInjection {
    public static IServiceCollection AddBLL(this IServiceCollection services) {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);

        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IReportFlagRepository, ReportFlagRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMatchRepository, MatchRepository>();

        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IReportFlagService, ReportFlagService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IMatchService, MatchService>();

        services.AddValidatorsFromAssemblyContaining<CreateReportDtoValidator>();

        return services;
    }
}