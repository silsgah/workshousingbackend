using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marital.Modules.MMDA.Api.Database;
using Marital.Modules.MMDA.Api.MMDAs;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Marital.Modules.MMDA.Api;
public static class MmdaModule
{
    public static void MapEndpoints(IEndpointRouteBuilder app)
    {
        CreateMmda.MapEndpoint(app);
        GetMmda.MapEndpoint(app);
    }

    public static IServiceCollection AddMmdaModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string databaseConnectionString = configuration.GetConnectionString("Database")!;

        services.AddDbContext<MmdaDbContext>(options =>
            options
                .UseNpgsql(
                    databaseConnectionString,
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Mmda))
                .UseSnakeCaseNamingConvention());

        return services;
    }
}
