
using Marital.Modules.MMDA.Infrastructure;
using Marital.Modules.Users.Infrastructure.Database;
using Marital.Modules.Venues.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Marital.Api.Extentions;

internal static class MigrationExtensions
{
    internal static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        ApplyMigration<MmdaDbContext>(scope);
        ApplyMigration<UsersDbContext>(scope);
        ApplyMigration<VenuesDbContext>(scope);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope)
        where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        context.Database.Migrate();
    }
}
