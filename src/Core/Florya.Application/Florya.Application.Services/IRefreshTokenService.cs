using System.Threading.Tasks;
using Florya.Domain.Entities;

namespace Florya.Application.Services;

public interface IRefreshTokenService
{
	Task<RefreshToken> CreateAsync(string userId);

	Task<RefreshToken?> GetActiveTokenAsync(string token);

	Task RevokeAsync(RefreshToken token, string? replacedByToken = null);

	Task RevokeAllForUserAsync(string userId);
}
