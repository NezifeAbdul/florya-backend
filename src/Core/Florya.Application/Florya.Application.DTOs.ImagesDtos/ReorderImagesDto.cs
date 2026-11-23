using System.Collections.Generic;

namespace Florya.Application.DTOs.ImagesDtos;

public class ReorderImagesDto
{
	public List<ImageOrderItem> Items { get; set; } = new List<ImageOrderItem>();
}
