using System;

namespace Florya.Domain.Entities;

public class RefreshToken : BaseEntity
{
	public string Token { get; set; } = string.Empty;

	public DateTime ExpiresAt { get; set; }

	public DateTime? RevokedAt { get; set; }

	public string? ReplacedByToken { get; set; }

	public string AppUserId { get; set; } = string.Empty;

	public AppUser AppUser { get; set; } = null;

	public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

	public bool IsRevoked => RevokedAt.HasValue;

	public bool IsActive => !IsRevoked && !IsExpired;
}
