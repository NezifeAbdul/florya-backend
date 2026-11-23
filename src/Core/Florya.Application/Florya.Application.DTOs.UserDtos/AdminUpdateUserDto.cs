namespace Florya.Application.DTOs.UserDtos;

public record AdminUpdateUserDto(string FirstName, string LastName, string? PhoneNumber, string? Address, string? City, string? Country, string? PostalCode, bool IsActive);
