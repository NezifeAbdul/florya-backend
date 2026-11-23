namespace Florya.Domain.Entities;

public class BasketItem : BaseEntity
{
	public int Quantity { get; set; }

	public string? SelectedSize { get; set; }

	public string? SelectedColor { get; set; }

	public decimal UnitPrice { get; set; }

	public int BasketId { get; set; }

	public int ProductId { get; set; }

	public Basket Basket { get; set; } = null;

	public Product Product { get; set; } = null;
}
