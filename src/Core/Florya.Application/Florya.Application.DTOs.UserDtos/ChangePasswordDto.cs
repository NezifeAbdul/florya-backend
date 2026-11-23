namespace Florya.Application.DTOs.UserDtos;

public record ChangePasswordDto(string CurrentPassword, string NewPassword, string ConfirmNewPassword);
