namespace Florya.Application.DTOs.BasketDtos;

public class BasketItemDto
{
	public int Id { get; set; }

	public int ProductId { get; set; }

	public string ProductTitleAz { get; set; } = string.Empty;

	public string ProductTitleEn { get; set; } = string.Empty;

	public string? ProductImage { get; set; }

	public string Slug { get; set; } = string.Empty;

	public decimal UnitPrice { get; set; }

	public int Quantity { get; set; }

	public string? SelectedSize { get; set; }

	public string? SelectedColor { get; set; }

	public int AvailableStock { get; set; }
}
