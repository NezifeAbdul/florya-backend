using System;

namespace Florya.Application.DTOs.ReviewDtos;

public class ReviewDto
{
	public int Id { get; set; }

	public int Rating { get; set; }

	public string Comment { get; set; } = string.Empty;

	public string UserFullName { get; set; } = string.Empty;

	public string AppUserId { get; set; } = string.Empty;

	public DateTime CreatedAt { get; set; }
}
