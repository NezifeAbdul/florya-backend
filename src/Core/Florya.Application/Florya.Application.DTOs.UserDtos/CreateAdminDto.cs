namespace Florya.Application.DTOs.UserDtos;

public record CreateAdminDto(string FirstName, string LastName, string Email, string Password, string? PhoneNumber, string? Address, string? City, string? Country, string? PostalCode);
