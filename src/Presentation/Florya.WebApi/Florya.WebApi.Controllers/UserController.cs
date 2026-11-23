using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.UserDtos;
using Florya.Application.Services;
using Florya.Application.Shared;
using Florya.Application.Validations.UserValidations;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/user")]
[Authorize(Roles = "Buyer")]
[Produces("application/json", new string[] { })]
public class UserController : ControllerBase
{
	private readonly IUserService _userService;

	private string CurrentUserId => User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier") ?? throw new UnauthorizedAccessException("Token etibarsızdır.");

	public UserController(IUserService userService)
	{
		_userService = userService;
	}

	[HttpGet("profile")]
	[ProducesResponseType(typeof(ApiResponse<UserProfileDto>), 200)]
	public async Task<IActionResult> GetProfile()
	{
		return Ok(ApiResponse<UserProfileDto>.Ok(await _userService.GetProfileAsync(CurrentUserId)));
	}

	[HttpPut("profile")]
	[ProducesResponseType(typeof(ApiResponse<UserProfileDto>), 200)]
	[ProducesResponseType(typeof(ApiResponse<object>), 400)]
	public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
	{
		UpdateProfileValidator validator = new UpdateProfileValidator();
		ValidationResult validation = await ((AbstractValidator<UpdateProfileDto>)(object)validator).ValidateAsync(dto, default(CancellationToken));
		if (!validation.IsValid)
		{
			return BadRequest(ApiResponse<object>.Fail(validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
		}
		return Ok(ApiResponse<UserProfileDto>.Ok(await _userService.UpdateProfileAsync(CurrentUserId, dto), "Profil yeniləndi."));
	}

	[HttpPatch("profile/change-password")]
	[ProducesResponseType(typeof(ApiResponse<object>), 200)]
	[ProducesResponseType(typeof(ApiResponse<object>), 400)]
	public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
	{
		ChangePasswordValidator validator = new ChangePasswordValidator();
		ValidationResult validation = await ((AbstractValidator<ChangePasswordDto>)(object)validator).ValidateAsync(dto, default(CancellationToken));
		if (!validation.IsValid)
		{
			return BadRequest(ApiResponse<object>.Fail(validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
		}
		try
		{
			await _userService.ChangePasswordAsync(CurrentUserId, dto);
			return Ok(ApiResponse<object>.Ok("Şifrə uğurla dəyişdirildi."));
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ApiResponse<object>.Fail(ex.Message));
		}
	}

	[HttpDelete("profile")]
	[ProducesResponseType(typeof(ApiResponse<object>), 200)]
	public async Task<IActionResult> DeleteAccount()
	{
		await _userService.DeleteAccountAsync(CurrentUserId);
		return Ok(ApiResponse<object>.Ok("Hesab silindi."));
	}
}
