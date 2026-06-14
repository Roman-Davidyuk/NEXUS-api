using Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContextInitializer(ApplicationDbContext context, ApplicationDbSeeder seeder)
{
    public async Task InitializeAsync()
    {
        await context.Database.MigrateAsync();
        
    }
}