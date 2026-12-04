using EventSphere360.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EventSphere360.API.Data;

public static class SeedData
{
    public static async Task InitializeAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        foreach (var role in new[] { "Admin", "Organiser", "Participant" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<int>(role));
        }

        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        await EnsureUser(userManager,
            app.Configuration["SeedUsers:AdminEmail"]!, app.Configuration["SeedUsers:AdminPassword"]!,
            "Development Admin", "Admin");
        await EnsureUser(userManager,
            app.Configuration["SeedUsers:OrganiserEmail"]!, app.Configuration["SeedUsers:OrganiserPassword"]!,
            "Development Organiser", "Organiser");

        var organiser = await userManager.FindByEmailAsync(app.Configuration["SeedUsers:OrganiserEmail"]!);
        if (organiser != null && !await db.Events.AnyAsync())
        {
            db.Events.AddRange(
                new EventItem { Title = "Tech Innovation Summit 2026", Description = "A conference about technology and innovation.", Venue = "Bhopal", Date = new DateTime(2026, 12, 15), Capacity = 200, IsPublished = true, CreatedByUserId = organiser.Id },
                new EventItem { Title = "Web Development Workshop", Description = "Learn modern web development technologies.", Venue = "Indore", Date = new DateTime(2026, 12, 20), Capacity = 100, IsPublished = true, CreatedByUserId = organiser.Id },
                new EventItem { Title = "AI and Machine Learning Conference", Description = "Explore AI and machine learning.", Venue = "Bengaluru", Date = new DateTime(2027, 1, 10), Capacity = 150, IsPublished = true, CreatedByUserId = organiser.Id }
            );
            await db.SaveChangesAsync();
        }
    }

    private static async Task EnsureUser(UserManager<AppUser> manager, string email, string password, string name, string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        var user = await manager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new AppUser { UserName = email, Email = email, FullName = name, EmailConfirmed = true };
            var result = await manager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await manager.IsInRoleAsync(user, role))
            await manager.AddToRoleAsync(user, role);
    }
}
