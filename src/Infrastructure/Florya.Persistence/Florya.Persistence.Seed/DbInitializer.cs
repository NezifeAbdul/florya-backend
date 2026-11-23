using System;
using System.Linq;
using System.Threading.Tasks;
using Florya.Application.Shared;
using Florya.Domain.Entities;
using Florya.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Florya.Persistence.Seed;

public static class DbInitializer
{
	public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
	{
		using IServiceScope scope = serviceProvider.CreateScope();
		UserManager<AppUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
		AdminSeedSettings adminSettings = scope.ServiceProvider.GetRequiredService<IOptions<AdminSeedSettings>>().Value;
		if (string.IsNullOrWhiteSpace(adminSettings.Email) || string.IsNullOrWhiteSpace(adminSettings.Password) || await userManager.FindByEmailAsync(adminSettings.Email) != null)
		{
			return;
		}
		AppUser admin = new AppUser
		{
			FirstName = adminSettings.FirstName,
			LastName = adminSettings.LastName,
			Email = adminSettings.Email,
			UserName = adminSettings.Email,
			Role = UserRole.Admin,
			IsActive = true,
			EmailConfirmed = true,
			CreatedAt = DateTime.UtcNow
		};
		IdentityResult result = await userManager.CreateAsync(admin, adminSettings.Password);
		if (result.Succeeded)
		{
			return;
		}
		string errors = string.Join("; ", result.Errors.Select((IdentityError e) => e.Description));
		throw new InvalidOperationException("Default admin yaradıla bilmədi: " + errors);
	}
}
