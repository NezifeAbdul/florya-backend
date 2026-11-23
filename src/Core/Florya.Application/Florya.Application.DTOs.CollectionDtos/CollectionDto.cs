namespace Florya.Application.DTOs.CollectionDtos;

public class CollectionDto
{
	public int Id { get; set; }

	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public string? Image { get; set; }

	public int ProductCount { get; set; }
}
