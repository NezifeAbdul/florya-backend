namespace Florya.Domain.Entities;

public class OrderItem : BaseEntity
{
	public int OrderId { get; set; }

	public Order Order { get; set; } = null;

	public int ProductId { get; set; }

	public string ProductTitle { get; set; } = null;

	public decimal UnitPrice { get; set; }

	public int Quantity { get; set; }

	public string? SelectedSize { get; set; }

	public string? SelectedColor { get; set; }
}
