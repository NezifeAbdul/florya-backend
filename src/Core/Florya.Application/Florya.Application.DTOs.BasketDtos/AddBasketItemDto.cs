namespace Florya.Application.DTOs.BasketDtos;

public class AddBasketItemDto
{
	public int ProductId { get; set; }

	public int Quantity { get; set; } = 1;

	public string? SelectedSize { get; set; }

	public string? SelectedColor { get; set; }
}
