using Social.Models;
using Microsoft.EntityFrameworkCore;

namespace Social.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SocialDbContext>();
        dbContext.Database.Migrate();
    }

    public static void AddSocialDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddSqlite<SocialDbContext>(connString);
    }
}