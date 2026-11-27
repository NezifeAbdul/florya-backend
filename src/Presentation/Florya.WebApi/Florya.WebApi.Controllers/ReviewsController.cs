using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Florya.Application.DTOs.ReviewDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
	private readonly IReviewService _reviewService;

	public ReviewsController(IReviewService reviewService)
	{
		_reviewService = reviewService;
	}

	[HttpGet]
	public async Task<IActionResult> GetLatest([FromQuery] int count = 10)
	{
		return Ok(await _reviewService.GetLatestAsync(count));
	}

	[HttpGet("product/{productId:int}")]
	public async Task<IActionResult> GetByProduct(int productId)
	{
		return Ok(await _reviewService.GetByProductIdAsync(productId));
	}

	[HttpPost]
	[Authorize]
	public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		try
		{
			return Ok(await _reviewService.CreateAsync(userId, dto));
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
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		try
		{
			bool isAdmin = User.IsInRole("Admin");
			await _reviewService.DeleteAsync(id, userId, isAdmin);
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
		catch (UnauthorizedAccessException)
		{
			return Forbid();
		}
	}
}
