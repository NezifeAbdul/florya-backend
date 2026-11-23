using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.UserDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class UserService : IUserService
{
	private readonly UserManager<AppUser> _userManager;

	public UserService(UserManager<AppUser> userManager)
	{
		_userManager = userManager;
	}

	public async Task<UserProfileDto> GetProfileAsync(string userId)
	{
		return MapToDto(await FindUserOrThrowAsync(userId));
	}

	public async Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto)
	{
		AppUser user = await FindUserOrThrowAsync(userId);
		user.FirstName = dto.FirstName;
		user.LastName = dto.LastName;
		user.PhoneNumber = dto.PhoneNumber;
		user.Address = dto.Address;
		user.City = dto.City;
		user.Country = dto.Country;
		user.PostalCode = dto.PostalCode;
		EnsureSucceeded(await _userManager.UpdateAsync(user));
		return MapToDto(user);
	}

	public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto)
	{
		AppUser user = await FindUserOrThrowAsync(userId);
		IdentityResult result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
		if (!result.Succeeded)
		{
			throw new InvalidOperationException(string.Join("; ", result.Errors.Select((IdentityError e) => e.Description)));
		}
	}

	public async Task DeleteAccountAsync(string userId)
	{
		AppUser user = await FindUserOrThrowAsync(userId);
		EnsureSucceeded(await _userManager.DeleteAsync(user));
	}

	public async Task<IEnumerable<UserProfileDto>> GetAllUsersAsync()
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<AppUser>((IQueryable<AppUser>)_userManager.Users.OrderByDescending((AppUser u) => u.CreatedAt), default(CancellationToken))).Select(MapToDto);
	}

	public async Task<UserProfileDto> GetUserByIdAsync(string userId)
	{
		return MapToDto(await FindUserOrThrowAsync(userId));
	}

	public async Task<UserProfileDto> CreateAdminAsync(CreateAdminDto dto)
	{
		if (await _userManager.FindByEmailAsync(dto.Email) != null)
		{
			throw new InvalidOperationException("Bu email artıq qeydiyyatdan keçib.");
		}
		AppUser admin = new AppUser
		{
			FirstName = dto.FirstName,
			LastName = dto.LastName,
			Email = dto.Email,
			UserName = dto.Email,
			PhoneNumber = dto.PhoneNumber,
			Address = dto.Address,
			City = dto.City,
			Country = dto.Country,
			PostalCode = dto.PostalCode,
			Role = UserRole.Admin,
			IsActive = true,
			EmailConfirmed = true
		};
		EnsureSucceeded(await _userManager.CreateAsync(admin, dto.Password));
		return MapToDto(admin);
	}

	public async Task<UserProfileDto> AdminUpdateUserAsync(string userId, AdminUpdateUserDto dto)
	{
		AppUser user = await FindUserOrThrowAsync(userId);
		user.FirstName = dto.FirstName;
		user.LastName = dto.LastName;
		user.PhoneNumber = dto.PhoneNumber;
		user.Address = dto.Address;
		user.City = dto.City;
		user.Country = dto.Country;
		user.PostalCode = dto.PostalCode;
		user.IsActive = dto.IsActive;
		EnsureSucceeded(await _userManager.UpdateAsync(user));
		return MapToDto(user);
	}

	public async Task SetUserActiveStatusAsync(string userId, bool isActive)
	{
		AppUser user = await FindUserOrThrowAsync(userId);
		user.IsActive = isActive;
		EnsureSucceeded(await _userManager.UpdateAsync(user));
	}

	public async Task AdminDeleteUserAsync(string userId)
	{
		AppUser user = await FindUserOrThrowAsync(userId);
		EnsureSucceeded(await _userManager.DeleteAsync(user));
	}

	private async Task<AppUser> FindUserOrThrowAsync(string userId)
	{
		AppUser user = await _userManager.FindByIdAsync(userId);
		if (user == null)
		{
			throw new KeyNotFoundException("İstifadəçi tapılmadı. ID: " + userId);
		}
		return user;
	}

	private static void EnsureSucceeded(IdentityResult result)
	{
		if (!result.Succeeded)
		{
			throw new InvalidOperationException(string.Join("; ", result.Errors.Select((IdentityError e) => e.Description)));
		}
	}

	private static UserProfileDto MapToDto(AppUser u)
	{
		return new UserProfileDto(u.Id, u.FirstName, u.LastName, u.Email, u.PhoneNumber, u.Address, u.City, u.Country, u.PostalCode, u.Role.ToString(), u.IsActive, u.CreatedAt);
	}
}
