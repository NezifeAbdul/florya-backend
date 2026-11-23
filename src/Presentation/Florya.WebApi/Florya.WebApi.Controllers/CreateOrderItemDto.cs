using System.ComponentModel.DataAnnotations;

namespace Florya.WebApi.Controllers;

public class CreateOrderItemDto
{
	[Required]
	public int ProductId { get; set; }

	[Range(1, 100)]
	public int Quantity { get; set; }

	public string? SelectedSize { get; set; }

	public string? SelectedColor { get; set; }
}
