using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class FaqCategory : BaseEntity
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public int DisplayOrder { get; set; }

	public ICollection<Faq> Faqs { get; set; } = new List<Faq>();
}
