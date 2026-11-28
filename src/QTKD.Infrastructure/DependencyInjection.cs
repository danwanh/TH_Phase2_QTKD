using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QTKD.Application.Contracts;
using QTKD.Application.Customers;
using QTKD.Application.Pricing;
using QTKD.Infrastructure.Persistence;
using QTKD.Infrastructure.Queries;

namespace QTKD.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionName = "QtkdDb";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString(ConnectionName);
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException(
                $"Missing connection string 'ConnectionStrings:{ConnectionName}'. " +
                "Set it with dotnet user-secrets or the ConnectionStrings__QtkdDb environment variable (see README).");

        services.AddDbContext<QtkdDbContext>(o => o
            .UseNpgsql(cs)
            .UseSnakeCaseNamingConvention());

        services.AddScoped<ICustomerQueryService, CustomerQueryService>();
        services.AddScoped<IContractQueryService, ContractQueryService>();
        services.AddScoped<IPriceListQueryService, PriceListQueryService>();
        return services;
    }
}
