using System;
using Microsoft.AspNetCore.Http;

namespace Florya.Application.DTOs.BlogDtos;

public class CreateBlogDto
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public string ExcerptAz { get; set; } = string.Empty;

	public string ExcerptEn { get; set; } = string.Empty;

	public string ContentAz { get; set; } = string.Empty;

	public string ContentEn { get; set; } = string.Empty;

	public string AuthorAz { get; set; } = string.Empty;

	public string AuthorEn { get; set; } = string.Empty;

	public bool IsPublished { get; set; } = false;

	public DateTime? PublishedAt { get; set; }

	public int BlogCategoryId { get; set; }

	public IFormFile? CoverImage { get; set; }
}
