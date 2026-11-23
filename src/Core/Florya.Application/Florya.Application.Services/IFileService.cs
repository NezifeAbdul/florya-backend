using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Florya.Application.Services;

public interface IFileService
{
	Task<string> SaveImageAsync(IFormFile file, string folder);

	void DeleteImage(string relativePath);
}
