using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FaqCategoriesController : ControllerBase
{
	private readonly AppDbContext _context;

	private readonly IValidator<CreateFaqCategoryDto> _createValidator;

	private readonly IValidator<UpdateFaqCategoryDto> _updateValidator;

	public FaqCategoriesController(AppDbContext context, IValidator<CreateFaqCategoryDto> createValidator, IValidator<UpdateFaqCategoryDto> updateValidator)
	{
		_context = context;
		_createValidator = createValidator;
		_updateValidator = updateValidator;
	}

	private static FaqCategoryDto ToDto(FaqCategory c, int faqCount)
	{
		return new FaqCategoryDto
		{
			Id = c.Id,
			TitleAz = c.TitleAz,
			TitleEn = c.TitleEn,
			DisplayOrder = c.DisplayOrder,
			FaqCount = faqCount
		};
	}

	[HttpGet]
	public async Task<ActionResult<List<FaqCategoryDto>>> GetAll()
	{
		return Ok(await EntityFrameworkQueryableExtensions.ToListAsync<FaqCategoryDto>(from c in EntityFrameworkQueryableExtensions.AsNoTracking<FaqCategory>((IQueryable<FaqCategory>)((DbContext)_context).Set<FaqCategory>())
			orderby c.DisplayOrder, c.Id
			select new FaqCategoryDto
			{
				Id = c.Id,
				TitleAz = c.TitleAz,
				TitleEn = c.TitleEn,
				DisplayOrder = c.DisplayOrder,
				FaqCount = c.Faqs.Count
			}, default(CancellationToken)));
	}

	[HttpGet("{id:int}")]
	public async Task<ActionResult<FaqCategoryDto>> GetById(int id)
	{
		FaqCategory category = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<FaqCategory>(EntityFrameworkQueryableExtensions.AsNoTracking<FaqCategory>((IQueryable<FaqCategory>)((DbContext)_context).Set<FaqCategory>()), (Expression<Func<FaqCategory, bool>>)((FaqCategory c) => c.Id == id), default(CancellationToken));
		if (category == null)
		{
			return NotFound();
		}
		return Ok(ToDto(category, await EntityFrameworkQueryableExtensions.CountAsync<Faq>((IQueryable<Faq>)_context.Faqs, (Expression<Func<Faq, bool>>)((Faq f) => f.FaqCategoryId == id), default(CancellationToken))));
	}

	[HttpPost]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<FaqCategoryDto>> Create([FromBody] CreateFaqCategoryDto dto)
	{
		ValidationResult result = await _createValidator.ValidateAsync(dto, default(CancellationToken));
		if (!result.IsValid)
		{
			return BadRequest(result.Errors.Select((ValidationFailure e) => e.ErrorMessage));
		}
		FaqCategory category = new FaqCategory
		{
			TitleAz = dto.TitleAz,
			TitleEn = dto.TitleEn,
			DisplayOrder = dto.DisplayOrder
		};
		((DbContext)_context).Set<FaqCategory>().Add(category);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return CreatedAtAction("GetById", new
		{
			id = category.Id
		}, ToDto(category, 0));
	}

	[HttpPut("{id:int}")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<FaqCategoryDto>> Update(int id, [FromBody] UpdateFaqCategoryDto dto)
	{
		ValidationResult result = await _updateValidator.ValidateAsync(dto, default(CancellationToken));
		if (!result.IsValid)
		{
			return BadRequest(result.Errors.Select((ValidationFailure e) => e.ErrorMessage));
		}
		FaqCategory category = await ((DbContext)_context).Set<FaqCategory>().FindAsync(new object[1] { id });
		if (category == null)
		{
			return NotFound();
		}
		category.TitleAz = dto.TitleAz;
		category.TitleEn = dto.TitleEn;
		category.DisplayOrder = dto.DisplayOrder;
		category.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return Ok(ToDto(category, await EntityFrameworkQueryableExtensions.CountAsync<Faq>((IQueryable<Faq>)_context.Faqs, (Expression<Func<Faq, bool>>)((Faq f) => f.FaqCategoryId == id), default(CancellationToken))));
	}

	[HttpDelete("{id:int}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> Delete(int id)
	{
		FaqCategory category = await ((DbContext)_context).Set<FaqCategory>().FindAsync(new object[1] { id });
		if (category == null)
		{
			return NotFound();
		}
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Faq>((IQueryable<Faq>)_context.Faqs, (Expression<Func<Faq, bool>>)((Faq f) => f.FaqCategoryId == id), default(CancellationToken)))
		{
			return Conflict(new
			{
				message = "Bu kateqoriyada suallar var. Əvvəlcə onları silin və ya başqa kateqoriyaya keçirin."
			});
		}
		((DbContext)_context).Set<FaqCategory>().Remove(category);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return NoContent();
	}
}
