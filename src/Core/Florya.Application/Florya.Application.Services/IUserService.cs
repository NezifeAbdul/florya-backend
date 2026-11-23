using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.UserDtos;

namespace Florya.Application.Services;

public interface IUserService
{
	Task<UserProfileDto> GetProfileAsync(string userId);

	Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto);

	Task ChangePasswordAsync(string userId, ChangePasswordDto dto);

	Task DeleteAccountAsync(string userId);

	Task<IEnumerable<UserProfileDto>> GetAllUsersAsync();

	Task<UserProfileDto> GetUserByIdAsync(string userId);

	Task<UserProfileDto> AdminUpdateUserAsync(string userId, AdminUpdateUserDto dto);

	Task SetUserActiveStatusAsync(string userId, bool isActive);

	Task AdminDeleteUserAsync(string userId);

	Task<UserProfileDto> CreateAdminAsync(CreateAdminDto dto);
}
