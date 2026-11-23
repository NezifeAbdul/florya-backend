namespace Florya.Application.DTOs.ProductLDtos;

public class ProductFilterDto
{
	public int? CategoryId { get; set; }

	public int? CollectionId { get; set; }

	public decimal? MinPrice { get; set; }

	public decimal? MaxPrice { get; set; }

	public string? Size { get; set; }

	public string? Color { get; set; }

	public bool? IsFeatured { get; set; }

	public string? Search { get; set; }

	public string? SortBy { get; set; }

	public int Page { get; set; } = 1;

	public int PageSize { get; set; } = 12;
}
