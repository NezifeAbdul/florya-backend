using System;
using System.IO;
using System.Threading.Tasks;
using Florya.Application.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Florya.Infrastructure.Services;

public class FileService : IFileService
{
	private readonly IWebHostEnvironment _env;

	public FileService(IWebHostEnvironment env)
	{
		_env = env;
	}

	private string GetWebRootPath()
	{
		if (!string.IsNullOrEmpty(_env.WebRootPath))
		{
			return _env.WebRootPath;
		}
		string text = Path.Combine(_env.ContentRootPath, "wwwroot");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public async Task<string> SaveImageAsync(IFormFile file, string folder)
	{
		string webRootPath = GetWebRootPath();
		string uploadsFolder = Path.Combine(webRootPath, "images", folder);
		if (!Directory.Exists(uploadsFolder))
		{
			Directory.CreateDirectory(uploadsFolder);
		}
		string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
		string fileName = $"{Guid.NewGuid()}{extension}";
		string fullPath = Path.Combine(uploadsFolder, fileName);
		string result;
		await using (FileStream stream = new FileStream(fullPath, FileMode.Create))
		{
			await file.CopyToAsync(stream);
			result = "/images/" + folder + "/" + fileName;
		}
		return result;
	}

	public void DeleteImage(string relativePath)
	{
		if (!string.IsNullOrWhiteSpace(relativePath))
		{
			string webRootPath = GetWebRootPath();
			string path = Path.Combine(webRootPath, relativePath.TrimStart('/'));
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
	}
}
