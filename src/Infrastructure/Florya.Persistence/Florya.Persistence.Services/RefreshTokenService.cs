using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class RefreshTokenService : IRefreshTokenService
{
	private readonly AppDbContext _context;

	private readonly IJwtService _jwtService;

	public RefreshTokenService(AppDbContext context, IJwtService jwtService)
	{
		_context = context;
		_jwtService = jwtService;
	}

	public async Task<RefreshToken> CreateAsync(string userId)
	{
		RefreshToken refreshToken = new RefreshToken
		{
			Token = _jwtService.GenerateRefreshTokenString(),
			ExpiresAt = _jwtService.GetRefreshTokenExpiration(),
			AppUserId = userId,
			CreatedAt = DateTime.UtcNow
		};
		((DbContext)_context).Set<RefreshToken>().Add(refreshToken);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return refreshToken;
	}

	public async Task<RefreshToken?> GetActiveTokenAsync(string token)
	{
		RefreshToken refreshToken = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<RefreshToken>((IQueryable<RefreshToken>)EntityFrameworkQueryableExtensions.Include<RefreshToken, AppUser>((IQueryable<RefreshToken>)((DbContext)_context).Set<RefreshToken>(), (Expression<Func<RefreshToken, AppUser>>)((RefreshToken rt) => rt.AppUser)), (Expression<Func<RefreshToken, bool>>)((RefreshToken rt) => rt.Token == token), default(CancellationToken));
		if (refreshToken == null)
		{
			return null;
		}
		if (!refreshToken.IsActive)
		{
			return null;
		}
		return refreshToken;
	}

	public async Task RevokeAsync(RefreshToken token, string? replacedByToken = null)
	{
		token.RevokedAt = DateTime.UtcNow;
		token.ReplacedByToken = replacedByToken;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task RevokeAllForUserAsync(string userId)
	{
		foreach (RefreshToken token in await EntityFrameworkQueryableExtensions.ToListAsync<RefreshToken>(((IQueryable<RefreshToken>)((DbContext)_context).Set<RefreshToken>()).Where((RefreshToken rt) => rt.AppUserId == userId && rt.RevokedAt == null), default(CancellationToken)))
		{
			token.RevokedAt = DateTime.UtcNow;
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}
}
