namespace Florya.Application.DTOs.UserDtos;

public record UpdateProfileDto(string FirstName, string LastName, string? PhoneNumber, string? Address, string? City, string? Country, string? PostalCode);
