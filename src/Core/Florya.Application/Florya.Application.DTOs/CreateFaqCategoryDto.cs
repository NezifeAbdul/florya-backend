namespace Florya.Application.DTOs;

public class CreateFaqCategoryDto
{
	public string TitleAz { get; set; } = null;

	public string TitleEn { get; set; } = null;

	public int DisplayOrder { get; set; }
}
