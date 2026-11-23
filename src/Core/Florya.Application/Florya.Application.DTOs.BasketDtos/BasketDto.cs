using System.Collections.Generic;
using System.Linq;

namespace Florya.Application.DTOs.BasketDtos;

public class BasketDto
{
	public int Id { get; set; }

	public List<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();

	public decimal TotalPrice => Items.Sum((BasketItemDto i) => i.UnitPrice * (decimal)i.Quantity);

	public int TotalItemCount => Items.Sum((BasketItemDto i) => i.Quantity);
}
