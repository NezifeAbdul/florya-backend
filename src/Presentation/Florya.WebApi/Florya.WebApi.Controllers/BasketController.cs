using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Florya.Application.DTOs.BasketDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BasketController : ControllerBase
{
	private readonly IBasketService _basketService;

	public BasketController(IBasketService basketService)
	{
		_basketService = basketService;
	}

	[HttpGet]
	public async Task<IActionResult> GetBasket()
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		return Ok(await _basketService.GetBasketAsync(userId));
	}

	[HttpPost("items")]
	public async Task<IActionResult> AddItem([FromBody] AddBasketItemDto dto)
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		try
		{
			return Ok(await _basketService.AddItemAsync(userId, dto));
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

	[HttpPut("items/{itemId:int}")]
	public async Task<IActionResult> UpdateItem(int itemId, [FromBody] UpdateBasketItemDto dto)
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		try
		{
			return Ok(await _basketService.UpdateItemAsync(userId, itemId, dto));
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

	[HttpDelete("items/{itemId:int}")]
	public async Task<IActionResult> RemoveItem(int itemId)
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		try
		{
			return Ok(await _basketService.RemoveItemAsync(userId, itemId));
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

	[HttpDelete]
	public async Task<IActionResult> ClearBasket()
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		await _basketService.ClearBasketAsync(userId);
		return NoContent();
	}
}
