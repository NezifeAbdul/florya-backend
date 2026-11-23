using System.ComponentModel.DataAnnotations;

namespace Florya.WebApi.Controllers;

public class CreateUserDto
{
	[Required]
	[MaxLength(100)]
	public string FirstName { get; set; } = null;

	[Required]
	[MaxLength(100)]
	public string LastName { get; set; } = null;

	[Required]
	[EmailAddress]
	public string Email { get; set; } = null;

	[Required]
	[MinLength(6)]
	public string Password { get; set; } = null;

	public string Role { get; set; } = "User";
}
