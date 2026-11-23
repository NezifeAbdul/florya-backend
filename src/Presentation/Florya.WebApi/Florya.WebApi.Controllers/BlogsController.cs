using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.BlogDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogsController : ControllerBase
{
	private readonly IBlogService _blogService;

	public BlogsController(IBlogService blogService)
	{
		_blogService = blogService;
	}

	[HttpGet]
	[Authorize]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await _blogService.GetAllBlogsAsync());
	}

	[HttpGet("published")]
	public async Task<IActionResult> GetPublished()
	{
		return Ok(await _blogService.GetAllBlogsAsync(onlyPublished: true));
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		BlogDto blog = await _blogService.GetBlogByIdAsync(id);
		if (blog == null)
		{
			return NotFound(new
			{
				message = $"Blog tapılmadı: {id}"
			});
		}
		return Ok(blog);
	}

	[HttpGet("slug/{slug}")]
	public async Task<IActionResult> GetBySlug(string slug)
	{
		BlogDto blog = await _blogService.GetBlogBySlugAsync(slug);
		if (blog == null)
		{
			return NotFound(new
			{
				message = "Blog tapılmadı: " + slug
			});
		}
		return Ok(blog);
	}

	[HttpGet("category/{categoryId:int}")]
	public async Task<IActionResult> GetByCategory(int categoryId)
	{
		return Ok(await _blogService.GetBlogsByCategoryAsync(categoryId));
	}

	[HttpPost]
	[Authorize]
	[Consumes("multipart/form-data", new string[] { })]
	public async Task<IActionResult> Create([FromForm] CreateBlogDto dto)
	{
		try
		{
			BlogDto created = await _blogService.CreateBlogAsync(dto);
			return CreatedAtAction("GetById", new
			{
				id = created.Id
			}, created);
		}
		catch (KeyNotFoundException ex)
		{
			KeyNotFoundException ex2 = ex;
			return NotFound(new
			{
				message = ex2.Message
			});
		}
		catch (InvalidOperationException ex3)
		{
			InvalidOperationException ex4 = ex3;
			return Conflict(new
			{
				message = ex4.Message
			});
		}
	}

	[HttpPut("{id:int}")]
	[Authorize]
	[Consumes("multipart/form-data", new string[] { })]
	public async Task<IActionResult> Update(int id, [FromForm] UpdateBlogDto dto)
	{
		try
		{
			return Ok(await _blogService.UpdateBlogAsync(id, dto));
		}
		catch (KeyNotFoundException ex)
		{
			KeyNotFoundException ex2 = ex;
			return NotFound(new
			{
				message = ex2.Message
			});
		}
		catch (InvalidOperationException ex3)
		{
			InvalidOperationException ex4 = ex3;
			return Conflict(new
			{
				message = ex4.Message
			});
		}
	}

	[HttpDelete("{id:int}")]
	[Authorize]
	public async Task<IActionResult> Delete(int id)
	{
		try
		{
			await _blogService.DeleteBlogAsync(id);
			return NoContent();
		}
		catch (KeyNotFoundException ex)
		{
			KeyNotFoundException ex2 = ex;
			return NotFound(new
			{
				message = ex2.Message
			});
		}
	}

	[HttpPatch("{id:int}/publish")]
	[Authorize]
	public async Task<IActionResult> Publish(int id)
	{
		try
		{
			await _blogService.PublishBlogAsync(id);
			return Ok(new
			{
				message = "Blog dərc edildi."
			});
		}
		catch (KeyNotFoundException ex)
		{
			KeyNotFoundException ex2 = ex;
			return NotFound(new
			{
				message = ex2.Message
			});
		}
	}

	[HttpPatch("{id:int}/unpublish")]
	[Authorize]
	public async Task<IActionResult> Unpublish(int id)
	{
		try
		{
			await _blogService.UnpublishBlogAsync(id);
			return Ok(new
			{
				message = "Blogun dərci geri alındı."
			});
		}
		catch (KeyNotFoundException ex)
		{
			KeyNotFoundException ex2 = ex;
			return NotFound(new
			{
				message = ex2.Message
			});
		}
	}
}
