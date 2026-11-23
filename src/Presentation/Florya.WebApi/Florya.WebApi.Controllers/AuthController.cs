using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.UserDtos;
using Florya.Application.Services;
using Florya.Application.Shared;
using Florya.Application.Validations.UserValidations;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json", new string[] { })]
public class AuthController : ControllerBase
{
	private readonly IAuthService _authService;

	public AuthController(IAuthService authService)
	{
		_authService = authService;
	}

	[HttpPost("register")]
	[ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), 201)]
	[ProducesResponseType(typeof(ApiResponse<object>), 400)]
	public async Task<IActionResult> Register([FromBody] RegisterDto dto)
	{
		RegisterValidator validator = new RegisterValidator();
		ValidationResult validation = await ((AbstractValidator<RegisterDto>)(object)validator).ValidateAsync(dto, default(CancellationToken));
		if (!validation.IsValid)
		{
			return BadRequest(ApiResponse<object>.Fail(validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
		}
		try
		{
			return CreatedAtAction("Register", ApiResponse<TokenResponseDto>.Ok(await _authService.RegisterAsync(dto), "Qeydiyyat uğurlu oldu."));
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ApiResponse<object>.Fail(ex.Message));
		}
	}

	[HttpPost("login")]
	[ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), 200)]
	[ProducesResponseType(typeof(ApiResponse<object>), 401)]
	public async Task<IActionResult> Login([FromBody] LoginDto dto)
	{
		LoginValidator validator = new LoginValidator();
		ValidationResult validation = await ((AbstractValidator<LoginDto>)(object)validator).ValidateAsync(dto, default(CancellationToken));
		if (!validation.IsValid)
		{
			return BadRequest(ApiResponse<object>.Fail(validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
		}
		try
		{
			return Ok(ApiResponse<TokenResponseDto>.Ok(await _authService.LoginAsync(dto), "Giriş uğurlu oldu."));
		}
		catch (UnauthorizedAccessException ex)
		{
			return Unauthorized(ApiResponse<object>.Fail(ex.Message));
		}
	}

	[HttpPost("refresh-token")]
	[ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), 200)]
	[ProducesResponseType(typeof(ApiResponse<object>), 400)]
	[ProducesResponseType(typeof(ApiResponse<object>), 401)]
	public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
	{
		RefreshTokenValidator validator = new RefreshTokenValidator();
		ValidationResult validation = await ((AbstractValidator<RefreshTokenRequestDto>)(object)validator).ValidateAsync(dto, default(CancellationToken));
		if (!validation.IsValid)
		{
			return BadRequest(ApiResponse<object>.Fail(validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
		}
		try
		{
			return Ok(ApiResponse<TokenResponseDto>.Ok(await _authService.RefreshTokenAsync(dto.RefreshToken), "Token yeniləndi."));
		}
		catch (UnauthorizedAccessException ex)
		{
			return Unauthorized(ApiResponse<object>.Fail(ex.Message));
		}
	}

	[HttpPost("revoke-token")]
	[ProducesResponseType(typeof(ApiResponse<object>), 200)]
	[ProducesResponseType(typeof(ApiResponse<object>), 401)]
	public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenRequestDto dto)
	{
		try
		{
			await _authService.RevokeTokenAsync(dto.RefreshToken);
			return Ok(ApiResponse<object>.Ok("Çıxış uğurlu oldu."));
		}
		catch (UnauthorizedAccessException ex)
		{
			UnauthorizedAccessException ex2 = ex;
			return Unauthorized(ApiResponse<object>.Fail(ex2.Message));
		}
	}
}
