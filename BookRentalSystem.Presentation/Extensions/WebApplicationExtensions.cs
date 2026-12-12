using BookRentalSystem.DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookRentalSystem.Presentation.Extensions;

public static class WebApplicationExtensions
{
    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<LibraryDbContext>();

        // Apply pending EF Core migrations
        await dbContext.Database.MigrateAsync();

        // Seed initial roles and Super Admin
        await DataSeeder.SeedAsync(scope.ServiceProvider);
    }
}