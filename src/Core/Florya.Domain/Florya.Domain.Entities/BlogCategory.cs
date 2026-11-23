using System.Collections.Generic;

namespace Florya.Domain.Entities;

public class BlogCategory : BaseEntity
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string Slug { get; set; } = string.Empty;

	public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
}
