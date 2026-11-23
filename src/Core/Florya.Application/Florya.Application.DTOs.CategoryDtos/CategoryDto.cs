namespace Florya.Application.DTOs.CategoryDtos;

public class CategoryDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public int ProductCount { get; set; }
}
