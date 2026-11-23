namespace Florya.Application.DTOs.ProductLDtos;

public class ProductListDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public decimal Price { get; set; }

	public decimal? DiscountPrice { get; set; }

	public string? PrimaryImage { get; set; }

	public string? HoverImage { get; set; }

	public bool IsActive { get; set; }

	public bool IsFeatured { get; set; }

	public int Stock { get; set; }

	public string CategoryTitleAz { get; set; } = string.Empty;

	public string CategoryTitleEn { get; set; } = string.Empty;

	public double AverageRating { get; set; }

	public int ReviewCount { get; set; }
}
