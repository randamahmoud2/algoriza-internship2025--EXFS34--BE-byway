using IntBroBack.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IntBroBack.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Seed Categories
        if (!await context.Categories.AnyAsync())
        {
            var categories = new[]
            {
                new Category { Name = "Fullstack", Description = "Full-stack development courses", IsActive = true },
                new Category { Name = "Backend", Description = "Backend development courses", IsActive = true },
                new Category { Name = "Frontend", Description = "Frontend development courses", IsActive = true },
                new Category { Name = "UX/UI Design", Description = "UX/UI design courses", IsActive = true }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }
    }
}




