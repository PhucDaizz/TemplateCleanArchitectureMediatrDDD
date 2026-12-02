using AuthService.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AuthService.API.Extensions
{
    public static class MigrationExtensions
    {
        /// <summary>
        /// Applies pending EF Core migrations on startup when Database:MigrateOnStartup is true
        /// (intended for local development and docker-compose; run migrations in your pipeline for production).
        /// </summary>
        public static async Task ApplyMigrationsIfEnabledAsync(this WebApplication app)
        {
            if (!app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
                return;

            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.MigrateAsync();
        }
    }
}
