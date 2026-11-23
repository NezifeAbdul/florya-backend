namespace Florya.Application.DTOs;

public class CreateFaqDto
{
	public int FaqCategoryId { get; set; }

	public string QuestionAz { get; set; } = null;

	public string QuestionEn { get; set; } = null;

	public string AnswerAz { get; set; } = null;

	public string AnswerEn { get; set; } = null;

	public int DisplayOrder { get; set; }

	public bool IsActive { get; set; } = true;
}
