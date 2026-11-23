using System;

namespace Florya.Application.DTOs.UserDtos;

public record UserProfileDto(string Id, string FirstName, string LastName, string Email, string? PhoneNumber, string? Address, string? City, string? Country, string? PostalCode, string Role, bool IsActive, DateTime CreatedAt);
