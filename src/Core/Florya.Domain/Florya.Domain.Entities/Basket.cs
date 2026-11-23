using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class Basket : BaseEntity
{
	public string AppUserId { get; set; } = string.Empty;

	public AppUser AppUser { get; set; } = null;

	public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
}
