using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.CategoryDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
	private readonly ICategoryService _categoryService;

	public CategoriesController(ICategoryService categoryService)
	{
		_categoryService = categoryService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await _categoryService.GetAllAsync());
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		CategoryDto category = await _categoryService.GetByIdAsync(id);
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
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
	{
		try
		{
			CategoryDto created = await _categoryService.CreateAsync(dto);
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
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
	{
		try
		{
			return Ok(await _categoryService.UpdateAsync(id, dto));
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
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> Delete(int id)
	{
		try
		{
			await _categoryService.DeleteAsync(id);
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
