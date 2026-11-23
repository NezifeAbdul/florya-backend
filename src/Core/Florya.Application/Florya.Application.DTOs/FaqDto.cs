namespace Florya.Application.DTOs;

public class FaqDto
{
	public int Id { get; set; }

	public int FaqCategoryId { get; set; }

	public string FaqCategoryTitleAz { get; set; } = string.Empty;

	public string FaqCategoryTitleEn { get; set; } = string.Empty;

	public string QuestionAz { get; set; } = null;

	public string QuestionEn { get; set; } = null;

	public string AnswerAz { get; set; } = null;

	public string AnswerEn { get; set; } = null;

	public int DisplayOrder { get; set; }

	public bool IsActive { get; set; }
}
