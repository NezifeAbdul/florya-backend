namespace Florya.Application.DTOs.ProductLDtos;

public class ProductImageDto
{
	public int Id { get; set; }

	public string Url { get; set; } = string.Empty;

	public int DisplayOrder { get; set; }

	public bool IsPrimary { get; set; }

	public bool IsHover { get; set; }
}
