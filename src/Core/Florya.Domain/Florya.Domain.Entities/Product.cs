using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class Product : BaseEntity
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public decimal Price { get; set; }

	public decimal? DiscountPrice { get; set; }

	public string? Sizes { get; set; }

	public string? Colors { get; set; }

	public int Stock { get; set; }

	public bool IsActive { get; set; } = true;

	public bool IsFeatured { get; set; } = false;

	public int CategoryId { get; set; }

	public int? CollectionId { get; set; }

	public Category Category { get; set; } = null;

	public Collection? Collection { get; set; }

	public ICollection<Image> Images { get; set; } = new List<Image>();

	public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
