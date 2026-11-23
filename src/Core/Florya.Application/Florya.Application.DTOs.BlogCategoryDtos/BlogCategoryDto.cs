namespace Florya.Application.DTOs.BlogCategoryDtos;

public class BlogCategoryDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public int BlogCount { get; set; }
}
