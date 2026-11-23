using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class Category : BaseEntity
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public ICollection<Product> Products { get; set; } = new List<Product>();
}
