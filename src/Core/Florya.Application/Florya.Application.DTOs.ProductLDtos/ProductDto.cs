using System;
using System.Collections.Generic;

namespace Florya.Application.DTOs.ProductLDtos;

public class ProductDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public decimal Price { get; set; }

	public decimal? DiscountPrice { get; set; }

	public List<string> Sizes { get; set; } = new List<string>();

	public List<string> Colors { get; set; } = new List<string>();

	public int Stock { get; set; }

	public bool IsActive { get; set; }

	public bool IsFeatured { get; set; }

	public int CategoryId { get; set; }

	public string CategoryTitleAz { get; set; } = string.Empty;

	public string CategoryTitleEn { get; set; } = string.Empty;

	public int? CollectionId { get; set; }

	public string? CollectionTitleAz { get; set; }

	public string? CollectionTitleEn { get; set; }

	public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();

	public double AverageRating { get; set; }

	public int ReviewCount { get; set; }

	public DateTime CreatedAt { get; set; }
}
