using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.CollectionDtos;
using Florya.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CollectionsController : ControllerBase
{
	private readonly ICollectionService _collectionService;

	public CollectionsController(ICollectionService collectionService)
	{
		_collectionService = collectionService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		return Ok(await _collectionService.GetAllAsync());
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		CollectionDto collection = await _collectionService.GetByIdAsync(id);
		if (collection == null)
		{
			return NotFound(new
			{
				message = $"Kolleksiya tapılmadı: {id}"
			});
		}
		return Ok(collection);
	}

	[HttpPost]
	[Authorize(Roles = "Admin")]
	[Consumes("multipart/form-data", new string[] { })]
	public async Task<IActionResult> Create([FromForm] CreateCollectionDto dto)
	{
		CollectionDto created = await _collectionService.CreateAsync(dto);
		return CreatedAtAction("GetById", new
		{
			id = created.Id
		}, created);
	}

	[HttpPut("{id:int}")]
	[Authorize(Roles = "Admin")]
	[Consumes("multipart/form-data", new string[] { })]
	public async Task<IActionResult> Update(int id, [FromForm] UpdateCollectionDto dto)
	{
		try
		{
			return Ok(await _collectionService.UpdateAsync(id, dto));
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

	[HttpDelete("{id:int}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> Delete(int id)
	{
		try
		{
			await _collectionService.DeleteAsync(id);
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
