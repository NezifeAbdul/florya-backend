namespace Florya.Domain.Entities;

public class Review : BaseEntity
{
	public int Rating { get; set; }

	public string Comment { get; set; } = string.Empty;

	public int ProductId { get; set; }

	public string AppUserId { get; set; } = string.Empty;

	public Product Product { get; set; } = null;

	public AppUser AppUser { get; set; } = null;
}
