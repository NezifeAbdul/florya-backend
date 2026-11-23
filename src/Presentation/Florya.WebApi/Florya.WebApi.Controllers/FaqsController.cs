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
public class FaqsController : ControllerBase
{
	private readonly AppDbContext _context;

	private readonly IValidator<CreateFaqDto> _createValidator;

	private readonly IValidator<UpdateFaqDto> _updateValidator;

	public FaqsController(AppDbContext context, IValidator<CreateFaqDto> createValidator, IValidator<UpdateFaqDto> updateValidator)
	{
		_context = context;
		_createValidator = createValidator;
		_updateValidator = updateValidator;
	}

	private static FaqDto ToDto(Faq f)
	{
		return new FaqDto
		{
			Id = f.Id,
			FaqCategoryId = f.FaqCategoryId,
			FaqCategoryTitleAz = (f.FaqCategory?.TitleAz ?? string.Empty),
			FaqCategoryTitleEn = (f.FaqCategory?.TitleEn ?? string.Empty),
			QuestionAz = f.QuestionAz,
			QuestionEn = f.QuestionEn,
			AnswerAz = f.AnswerAz,
			AnswerEn = f.AnswerEn,
			DisplayOrder = f.DisplayOrder,
			IsActive = f.IsActive
		};
	}

	[HttpGet]
	public async Task<ActionResult<List<FaqDto>>> GetAll([FromQuery] int? categoryId)
	{
		IQueryable<Faq> query = ((IQueryable<Faq>)EntityFrameworkQueryableExtensions.Include<Faq, FaqCategory>(EntityFrameworkQueryableExtensions.AsNoTracking<Faq>((IQueryable<Faq>)_context.Faqs), (Expression<Func<Faq, FaqCategory>>)((Faq f) => f.FaqCategory))).Where((Faq f) => f.IsActive);
		if (categoryId.HasValue)
		{
			query = query.Where((Faq f) => f.FaqCategoryId == ((int?)categoryId).Value);
		}
		return Ok((await EntityFrameworkQueryableExtensions.ToListAsync<Faq>((IQueryable<Faq>)(from f in query
			orderby f.DisplayOrder, f.Id
			select f), default(CancellationToken))).Select(ToDto).ToList());
	}

	[HttpGet("admin")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<List<FaqDto>>> GetAllAdmin()
	{
		return Ok((await EntityFrameworkQueryableExtensions.ToListAsync<Faq>((IQueryable<Faq>)(from f in (IQueryable<Faq>)EntityFrameworkQueryableExtensions.Include<Faq, FaqCategory>(EntityFrameworkQueryableExtensions.AsNoTracking<Faq>((IQueryable<Faq>)_context.Faqs), (Expression<Func<Faq, FaqCategory>>)((Faq f) => f.FaqCategory))
			orderby f.DisplayOrder, f.Id
			select f), default(CancellationToken))).Select(ToDto).ToList());
	}

	[HttpGet("{id:int}")]
	public async Task<ActionResult<FaqDto>> GetById(int id)
	{
		Faq item = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Faq>((IQueryable<Faq>)EntityFrameworkQueryableExtensions.Include<Faq, FaqCategory>(EntityFrameworkQueryableExtensions.AsNoTracking<Faq>((IQueryable<Faq>)_context.Faqs), (Expression<Func<Faq, FaqCategory>>)((Faq f) => f.FaqCategory)), (Expression<Func<Faq, bool>>)((Faq f) => f.Id == id && f.IsActive), default(CancellationToken));
		if (item == null)
		{
			return NotFound();
		}
		return Ok(ToDto(item));
	}

	[HttpPost]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<FaqDto>> Create([FromBody] CreateFaqDto dto)
	{
		ValidationResult result = await _createValidator.ValidateAsync(dto, default(CancellationToken));
		if (!result.IsValid)
		{
			return BadRequest(result.Errors.Select((ValidationFailure e) => e.ErrorMessage));
		}
		FaqCategory category = await ((DbContext)_context).Set<FaqCategory>().FindAsync(new object[1] { dto.FaqCategoryId });
		if (category == null)
		{
			return BadRequest(new
			{
				message = $"FAQ kateqoriyası tapılmadı: {dto.FaqCategoryId}"
			});
		}
		Faq faq = new Faq
		{
			FaqCategoryId = dto.FaqCategoryId,
			QuestionAz = dto.QuestionAz,
			QuestionEn = dto.QuestionEn,
			AnswerAz = dto.AnswerAz,
			AnswerEn = dto.AnswerEn,
			DisplayOrder = dto.DisplayOrder,
			IsActive = dto.IsActive
		};
		_context.Faqs.Add(faq);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		faq.FaqCategory = category;
		return CreatedAtAction("GetById", new
		{
			id = faq.Id
		}, ToDto(faq));
	}

	[HttpPut("{id:int}")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<FaqDto>> Update(int id, [FromBody] UpdateFaqDto dto)
	{
		ValidationResult result = await _updateValidator.ValidateAsync(dto, default(CancellationToken));
		if (!result.IsValid)
		{
			return BadRequest(result.Errors.Select((ValidationFailure e) => e.ErrorMessage));
		}
		Faq faq = await _context.Faqs.FindAsync(new object[1] { id });
		if (faq == null)
		{
			return NotFound();
		}
		FaqCategory category = await ((DbContext)_context).Set<FaqCategory>().FindAsync(new object[1] { dto.FaqCategoryId });
		if (category == null)
		{
			return BadRequest(new
			{
				message = $"FAQ kateqoriyası tapılmadı: {dto.FaqCategoryId}"
			});
		}
		faq.FaqCategoryId = dto.FaqCategoryId;
		faq.QuestionAz = dto.QuestionAz;
		faq.QuestionEn = dto.QuestionEn;
		faq.AnswerAz = dto.AnswerAz;
		faq.AnswerEn = dto.AnswerEn;
		faq.DisplayOrder = dto.DisplayOrder;
		faq.IsActive = dto.IsActive;
		faq.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		faq.FaqCategory = category;
		return Ok(ToDto(faq));
	}

	[HttpDelete("{id:int}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> Delete(int id)
	{
		Faq faq = await _context.Faqs.FindAsync(new object[1] { id });
		if (faq == null)
		{
			return NotFound();
		}
		_context.Faqs.Remove(faq);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return NoContent();
	}
}
