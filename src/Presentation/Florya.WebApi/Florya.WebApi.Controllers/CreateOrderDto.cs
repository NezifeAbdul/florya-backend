using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Florya.WebApi.Controllers;

public class CreateOrderDto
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

	[MaxLength(50)]
	public string? Phone { get; set; }

	[Required]
	[MaxLength(300)]
	public string Address { get; set; } = null;

	[Required]
	[MaxLength(100)]
	public string City { get; set; } = null;

	[Required]
	[MaxLength(100)]
	public string Country { get; set; } = null;

	[MaxLength(20)]
	public string? PostalCode { get; set; }

	[Required]
	[MinLength(1)]
	public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
}
