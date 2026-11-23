using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.ImagesDtos;
using Florya.Application.DTOs.ProductLDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
	private readonly IProductService _productService;

	public ProductsController(IProductService productService)
	{
		_productService = productService;
	}

	[HttpGet]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> GetAll([FromQuery] ProductFilterDto filter)
	{
		return Ok(await _productService.GetAllAsync(filter));
	}

	[HttpGet("shop")]
	public async Task<IActionResult> GetShopProducts([FromQuery] ProductFilterDto filter)
	{
		return Ok(await _productService.GetAllAsync(filter, onlyActive: true));
	}

	[HttpGet("featured")]
	public async Task<IActionResult> GetFeatured([FromQuery] int count = 8)
	{
		return Ok(await _productService.GetFeaturedAsync(count));
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		ProductDto product = await _productService.GetByIdAsync(id);
		if (product == null)
		{
			return NotFound(new
			{
				message = $"Məhsul tapılmadı: {id}"
			});
		}
		return Ok(product);
	}

	[HttpGet("slug/{slug}")]
	public async Task<IActionResult> GetBySlug(string slug)
	{
		ProductDto product = await _productService.GetBySlugAsync(slug);
		if (product == null)
		{
			return NotFound(new
			{
				message = "Məhsul tapılmadı: " + slug
			});
		}
		return Ok(product);
	}

	[HttpPost]
	[Authorize(Roles = "Admin")]
	[Consumes("multipart/form-data", new string[] { })]
	public async Task<IActionResult> Create([FromForm] CreateProductDto dto)
	{
		try
		{
			ProductDto created = await _productService.CreateAsync(dto);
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
	[Authorize(Roles = "Admin")]
	[Consumes("multipart/form-data", new string[] { })]
	public async Task<IActionResult> Update(int id, [FromForm] UpdateProductDto dto)
	{
		try
		{
			return Ok(await _productService.UpdateAsync(id, dto));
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
			await _productService.DeleteAsync(id);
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

	[HttpDelete("{productId:int}/images/{imageId:int}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> DeleteImage(int productId, int imageId)
	{
		try
		{
			await _productService.DeleteImageAsync(productId, imageId);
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

	[HttpPatch("{productId:int}/images/{imageId:int}/set-primary")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> SetPrimaryImage(int productId, int imageId)
	{
		try
		{
			await _productService.SetPrimaryImageAsync(productId, imageId);
			return Ok(new
			{
				message = "Əsas şəkil təyin edildi."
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

	[HttpPatch("{productId:int}/images/{imageId:int}/set-hover")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> SetHoverImage(int productId, int imageId)
	{
		try
		{
			await _productService.SetHoverImageAsync(productId, imageId);
			return Ok(new
			{
				message = "Hover şəkli təyin edildi."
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

	[HttpPatch("{productId:int}/images/reorder")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> ReorderImages(int productId, [FromBody] ReorderImagesDto dto)
	{
		await _productService.ReorderImagesAsync(productId, dto);
		return Ok(new
		{
			message = "Şəkil sırası yeniləndi."
		});
	}
}
