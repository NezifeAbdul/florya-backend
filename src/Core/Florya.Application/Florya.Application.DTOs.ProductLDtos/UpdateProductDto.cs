using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace Florya.Application.DTOs.ProductLDtos;

public class UpdateProductDto
{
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

	public int? CollectionId { get; set; }

	public List<IFormFile>? NewImages { get; set; }
}
