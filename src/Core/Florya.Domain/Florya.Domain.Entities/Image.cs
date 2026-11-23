namespace Florya.Domain.Entities;

public class Image : BaseEntity
{
	public string FileName { get; set; } = string.Empty;

	public int DisplayOrder { get; set; }

	public bool IsPrimary { get; set; } = false;

	public bool IsHover { get; set; } = false;

	public int ProductId { get; set; }

	public Product Product { get; set; } = null;
}
