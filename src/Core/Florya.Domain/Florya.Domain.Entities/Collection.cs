using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class Collection : BaseEntity
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string? Image { get; set; }

	public ICollection<Product> Products { get; set; } = new List<Product>();
}
