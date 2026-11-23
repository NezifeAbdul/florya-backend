using System;

namespace Florya.Application.DTOs.UserDtos;

public record TokenResponseDto(string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken, DateTime RefreshTokenExpiresAt, string Role);
