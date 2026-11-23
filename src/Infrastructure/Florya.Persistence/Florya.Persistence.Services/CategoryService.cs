using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.CategoryDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class CategoryService : ICategoryService
{
	private readonly AppDbContext _context;

	public CategoryService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<CategoryDto>> GetAllAsync()
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Category>((IQueryable<Category>)(from c in EntityFrameworkQueryableExtensions.AsNoTracking<Category>((IQueryable<Category>)EntityFrameworkQueryableExtensions.Include<Category, ICollection<Product>>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, ICollection<Product>>>)((Category c) => c.Products)))
			orderby c.TitleAz
			select c), default(CancellationToken))).Select(MapToDto);
	}

	public async Task<CategoryDto?> GetByIdAsync(int id)
	{
		Category category = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Category>(EntityFrameworkQueryableExtensions.AsNoTracking<Category>((IQueryable<Category>)EntityFrameworkQueryableExtensions.Include<Category, ICollection<Product>>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, ICollection<Product>>>)((Category c) => c.Products))), (Expression<Func<Category, bool>>)((Category c) => c.Id == id), default(CancellationToken));
		return (category == null) ? null : MapToDto(category);
	}

	public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
	{
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Category>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, bool>>)((Category c) => c.Slug == dto.Slug), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		Category category = new Category
		{
			TitleAz = dto.TitleAz,
			TitleEn = dto.TitleEn,
			Slug = dto.Slug,
			CreatedAt = DateTime.UtcNow
		};
		_context.Categories.Add(category);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetByIdAsync(category.Id)) ?? throw new Exception("Kateqoriya yaradıla bilmədi.");
	}

	public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto)
	{
		Category category = (await _context.Categories.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Kateqoriya tapılmadı: {id}");
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Category>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, bool>>)((Category c) => c.Slug == dto.Slug && c.Id != id), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		category.TitleAz = dto.TitleAz;
		category.TitleEn = dto.TitleEn;
		category.Slug = dto.Slug;
		category.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetByIdAsync(category.Id)) ?? throw new Exception("Kateqoriya yenilənə bilmədi.");
	}

	public async Task DeleteAsync(int id)
	{
		Category category = (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Category>((IQueryable<Category>)EntityFrameworkQueryableExtensions.Include<Category, ICollection<Product>>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, ICollection<Product>>>)((Category c) => c.Products)), (Expression<Func<Category, bool>>)((Category c) => c.Id == id), default(CancellationToken))) ?? throw new KeyNotFoundException($"Kateqoriya tapılmadı: {id}");
		if (category.Products.Any())
		{
			throw new InvalidOperationException("Bu kateqoriyaya aid məhsullar mövcuddur. Əvvəlcə məhsulları silin və ya başqa kateqoriyaya köçürün.");
		}
		_context.Categories.Remove(category);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	private static CategoryDto MapToDto(Category c)
	{
		return new CategoryDto
		{
			Id = c.Id,
			TitleAz = c.TitleAz,
			TitleEn = c.TitleEn,
			Slug = c.Slug,
			ProductCount = (c.Products?.Count ?? 0)
		};
	}
}
