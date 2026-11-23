namespace Florya.Application.DTOs.UserDtos;

public record RegisterDto(string FirstName, string LastName, string Email, string Password, string ConfirmPassword, string? Address, string? City, string? Country, string? PostalCode);
