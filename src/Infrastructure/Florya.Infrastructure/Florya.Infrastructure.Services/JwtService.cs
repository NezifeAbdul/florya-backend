using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Florya.Application.Services;
using Florya.Application.Shared.Settings;
using Florya.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Florya.Infrastructure.Services;

public class JwtService : IJwtService
{
	private readonly JwtSettings _settings;

	public JwtService(IOptions<JwtSettings> options)
	{
		_settings = options.Value;
	}

	public string GenerateAccessToken(AppUser user)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		SymmetricSecurityKey val = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
		SigningCredentials val2 = new SigningCredentials((SecurityKey)(object)val, "HS256");
		List<Claim> list = new List<Claim>
		{
			new Claim("sub", user.Id),
			new Claim("email", user.Email),
			new Claim("jti", Guid.NewGuid().ToString()),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", user.Id),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", user.Email),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", user.FirstName),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", user.LastName),
			new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", user.Role.ToString())
		};
		string issuer = _settings.Issuer;
		string audience = _settings.Audience;
		DateTime? dateTime = GetAccessTokenExpiration();
		SigningCredentials val3 = val2;
		JwtSecurityToken val4 = new JwtSecurityToken(issuer, audience, (IEnumerable<Claim>)list, (DateTime?)null, dateTime, val3);
		return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)val4);
	}

	public DateTime GetAccessTokenExpiration()
	{
		return DateTime.UtcNow.AddMinutes(_settings.ExpiresInMinutes);
	}

	public string GenerateRefreshTokenString()
	{
		byte[] bytes = RandomNumberGenerator.GetBytes(64);
		return Convert.ToBase64String(bytes);
	}

	public DateTime GetRefreshTokenExpiration()
	{
		return DateTime.UtcNow.AddDays(_settings.RefreshTokenExpiresInDays);
	}
}
