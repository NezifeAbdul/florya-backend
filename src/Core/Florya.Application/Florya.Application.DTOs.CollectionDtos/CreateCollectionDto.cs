using Microsoft.AspNetCore.Http;

namespace Florya.Application.DTOs.CollectionDtos;

public class CreateCollectionDto
{
	public string TitleAz { get; set; } = string.Empty;

	public string TitleEn { get; set; } = string.Empty;

	public IFormFile? Image { get; set; }
}
