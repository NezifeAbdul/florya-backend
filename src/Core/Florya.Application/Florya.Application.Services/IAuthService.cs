using System.Threading.Tasks;
using Florya.Application.DTOs.UserDtos;

namespace Florya.Application.Services;

public interface IAuthService
{
	Task<TokenResponseDto> RegisterAsync(RegisterDto dto);

	Task<TokenResponseDto> LoginAsync(LoginDto dto);

	Task<TokenResponseDto> RefreshTokenAsync(string refreshToken);

	Task RevokeTokenAsync(string refreshToken);
}
