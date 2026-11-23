namespace Florya.Application.DTOs;

public class FaqCategoryDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public int DisplayOrder { get; set; }

	public int FaqCount { get; set; }
}
