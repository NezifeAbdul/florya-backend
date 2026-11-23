using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.BlogCategoryDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogCategoriesController : ControllerBase
{
	private readonly IBlogService _blogService;

	public BlogCategoriesController(IBlogService blogService)
	{
		_blogService = blogService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await _blogService.GetAllCategoriesAsync());
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		BlogCategoryDto category = await _blogService.GetCategoryByIdAsync(id);
		if (category == null)
		{
			return NotFound(new
			{
				message = $"Kateqoriya tapılmadı: {id}"
			});
		}
		return Ok(category);
	}

	[HttpPost]
	[Authorize]
	public async Task<IActionResult> Create([FromBody] CreateBlogCategoryDto dto)
	{
		try
		{
			BlogCategoryDto created = await _blogService.CreateCategoryAsync(dto);
			return CreatedAtAction("GetById", new
			{
				id = created.Id
			}, created);
		}
		catch (InvalidOperationException ex)
		{
			InvalidOperationException ex2 = ex;
			return Conflict(new
			{
				message = ex2.Message
			});
		}
	}

	[HttpPut("{id:int}")]
	[Authorize]
	public async Task<IActionResult> Update(int id, [FromBody] UpdateBlogCategoryDto dto)
	{
		try
		{
			return Ok(await _blogService.UpdateCategoryAsync(id, dto));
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
			await _blogService.DeleteCategoryAsync(id);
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
		catch (InvalidOperationException ex3)
		{
			InvalidOperationException ex4 = ex3;
			return Conflict(new
			{
				message = ex4.Message
			});
		}
	}
}
