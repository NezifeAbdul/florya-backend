using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Florya.Domain.Entities;
using Florya.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
	private readonly UserManager<AppUser> _userManager;

	public AdminUsersController(UserManager<AppUser> userManager)
	{
		_userManager = userManager;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await EntityFrameworkQueryableExtensions.ToListAsync(from u in EntityFrameworkQueryableExtensions.AsNoTracking<AppUser>(_userManager.Users)
			orderby u.CreatedAt descending
			select new
			{
				Id = u.Id,
				FirstName = u.FirstName,
				LastName = u.LastName,
				Email = u.Email,
				Role = u.Role.ToString(),
				IsActive = u.IsActive,
				CreatedAt = u.CreatedAt
			}, default(CancellationToken)));
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
	{
		if (await _userManager.FindByEmailAsync(dto.Email) != null)
		{
			return BadRequest("Bu email artıq qeydiyyatdan keçib");
		}
		AppUser user = new AppUser
		{
			FirstName = dto.FirstName.Trim(),
			LastName = dto.LastName.Trim(),
			Email = dto.Email.Trim(),
			UserName = dto.Email.Trim(),
			EmailConfirmed = true,
			IsActive = true,
			CreatedAt = DateTime.UtcNow
		};
		if (Enum.TryParse<UserRole>(dto.Role, ignoreCase: true, out var role))
		{
			user.Role = role;
		}
		IdentityResult result = await _userManager.CreateAsync(user, dto.Password);
		if (!result.Succeeded)
		{
			return BadRequest(result.Errors.Select((IdentityError e) => e.Description));
		}
		return Ok(new { user.Id });
	}

	[HttpPatch("{id}/status")]
	public async Task<IActionResult> SetStatus(string id, [FromQuery] bool isActive)
	{
		AppUser user = await _userManager.FindByIdAsync(id);
		if (user == null)
		{
			return NotFound();
		}
		user.IsActive = isActive;
		await _userManager.UpdateAsync(user);
		return NoContent();
	}
}
