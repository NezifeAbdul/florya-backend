using System;

namespace Florya.Application.DTOs.BlogDtos;

public class BlogDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public string ExcerptAz { get; set; } = string.Empty;

	public string ExcerptEn { get; set; } = string.Empty;

	public string ContentAz { get; set; } = string.Empty;

	public string ContentEn { get; set; } = string.Empty;

	public string CoverImage { get; set; } = string.Empty;

	public string AuthorAz { get; set; } = string.Empty;

	public string AuthorEn { get; set; } = string.Empty;

	public bool IsPublished { get; set; }

	public DateTime? PublishedAt { get; set; }

	public DateTime CreatedAt { get; set; }

	public int BlogCategoryId { get; set; }

	public string CategoryTitleAz { get; set; } = string.Empty;

	public string CategoryTitleEn { get; set; } = string.Empty;
}
