using System;
using Florya.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Florya.Domain.Entities;

public class AppUser : IdentityUser
{
	public string FirstName { get; set; } = string.Empty;

	public string LastName { get; set; } = string.Empty;

	public UserRole Role { get; set; } = UserRole.Buyer;

	public bool IsActive { get; set; } = true;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public string? AvatarUrl { get; set; }

	public string? Address { get; set; }

	public string? City { get; set; }

	public string? Country { get; set; }

	public string? PostalCode { get; set; }
}
