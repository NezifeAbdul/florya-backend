using System;
using Florya.Domain.Entities;

namespace Florya.Application.Services;

public interface IJwtService
{
	string GenerateAccessToken(AppUser user);

	DateTime GetAccessTokenExpiration();

	string GenerateRefreshTokenString();

	DateTime GetRefreshTokenExpiration();
}
