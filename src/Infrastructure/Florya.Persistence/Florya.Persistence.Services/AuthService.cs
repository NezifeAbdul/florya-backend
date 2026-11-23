using System;
using System.Linq;
using System.Threading.Tasks;
using Florya.Application.DTOs.UserDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Florya.Persistence.Services;

public class AuthService : IAuthService
{
	private readonly UserManager<AppUser> _userManager;

	private readonly IJwtService _jwtService;

	private readonly IRefreshTokenService _refreshTokenService;

	public AuthService(UserManager<AppUser> userManager, IJwtService jwtService, IRefreshTokenService refreshTokenService)
	{
		_userManager = userManager;
		_jwtService = jwtService;
		_refreshTokenService = refreshTokenService;
	}

	public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto)
	{
		if (await _userManager.FindByEmailAsync(dto.Email) != null)
		{
			throw new InvalidOperationException("Bu email artıq qeydiyyatdan keçib.");
		}
		AppUser user = new AppUser
		{
			FirstName = dto.FirstName,
			LastName = dto.LastName,
			Email = dto.Email,
			UserName = dto.Email,
			Address = dto.Address,
			City = dto.City,
			Country = dto.Country,
			PostalCode = dto.PostalCode,
			Role = UserRole.Buyer,
			IsActive = true
		};
		IdentityResult result = await _userManager.CreateAsync(user, dto.Password);
		if (!result.Succeeded)
		{
			string errors = string.Join("; ", result.Errors.Select((IdentityError e) => e.Description));
			throw new InvalidOperationException(errors);
		}
		return await GenerateTokenResponseAsync(user);
	}

	public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
	{
		AppUser user = (await _userManager.FindByEmailAsync(dto.Email)) ?? throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır.");
		if (!user.IsActive)
		{
			throw new UnauthorizedAccessException("Hesabınız deaktiv edilib.");
		}
		if (await _userManager.IsLockedOutAsync(user))
		{
			throw new UnauthorizedAccessException("Hesabınız müvəqqəti kilidlənib. Bir az sonra yenidən cəhd edin.");
		}
		if (!(await _userManager.CheckPasswordAsync(user, dto.Password)))
		{
			await _userManager.AccessFailedAsync(user);
			throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır.");
		}
		await _userManager.ResetAccessFailedCountAsync(user);
		return await GenerateTokenResponseAsync(user);
	}

	public async Task<TokenResponseDto> RefreshTokenAsync(string refreshToken)
	{
		RefreshToken existingToken = (await _refreshTokenService.GetActiveTokenAsync(refreshToken)) ?? throw new UnauthorizedAccessException("Refresh token etibarsızdır və ya vaxtı bitib.");
		AppUser user = existingToken.AppUser;
		if (!user.IsActive)
		{
			throw new UnauthorizedAccessException("Hesabınız deaktiv edilib.");
		}
		RefreshToken newRefreshToken = await _refreshTokenService.CreateAsync(user.Id);
		await _refreshTokenService.RevokeAsync(existingToken, newRefreshToken.Token);
		string accessToken = _jwtService.GenerateAccessToken(user);
		return new TokenResponseDto(accessToken, _jwtService.GetAccessTokenExpiration(), newRefreshToken.Token, newRefreshToken.ExpiresAt, user.Role.ToString());
	}

	public async Task RevokeTokenAsync(string refreshToken)
	{
		RefreshToken existingToken = (await _refreshTokenService.GetActiveTokenAsync(refreshToken)) ?? throw new UnauthorizedAccessException("Refresh token etibarsızdır və ya artıq ləğv edilib.");
		await _refreshTokenService.RevokeAsync(existingToken);
	}

	private async Task<TokenResponseDto> GenerateTokenResponseAsync(AppUser user)
	{
		string accessToken = _jwtService.GenerateAccessToken(user);
		RefreshToken refreshToken = await _refreshTokenService.CreateAsync(user.Id);
		return new TokenResponseDto(accessToken, _jwtService.GetAccessTokenExpiration(), refreshToken.Token, refreshToken.ExpiresAt, user.Role.ToString());
	}
}
