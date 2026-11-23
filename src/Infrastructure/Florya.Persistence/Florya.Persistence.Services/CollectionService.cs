using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.CollectionDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class CollectionService : ICollectionService
{
	private readonly AppDbContext _context;

	private readonly IFileService _fileService;

	private const string ImageFolder = "collections";

	public CollectionService(AppDbContext context, IFileService fileService)
	{
		_context = context;
		_fileService = fileService;
	}

	public async Task<IEnumerable<CollectionDto>> GetAllAsync()
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Collection>((IQueryable<Collection>)(from c in EntityFrameworkQueryableExtensions.AsNoTracking<Collection>((IQueryable<Collection>)EntityFrameworkQueryableExtensions.Include<Collection, ICollection<Product>>((IQueryable<Collection>)_context.Collections, (Expression<Func<Collection, ICollection<Product>>>)((Collection c) => c.Products)))
			orderby c.TitleAz
			select c), default(CancellationToken))).Select(MapToDto);
	}

	public async Task<CollectionDto?> GetByIdAsync(int id)
	{
		Collection collection = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Collection>(EntityFrameworkQueryableExtensions.AsNoTracking<Collection>((IQueryable<Collection>)EntityFrameworkQueryableExtensions.Include<Collection, ICollection<Product>>((IQueryable<Collection>)_context.Collections, (Expression<Func<Collection, ICollection<Product>>>)((Collection c) => c.Products))), (Expression<Func<Collection, bool>>)((Collection c) => c.Id == id), default(CancellationToken));
		return (collection == null) ? null : MapToDto(collection);
	}

	public async Task<CollectionDto> CreateAsync(CreateCollectionDto dto)
	{
		string text = ((dto.Image == null) ? null : (await _fileService.SaveImageAsync(dto.Image, "collections")));
		string imagePath = text;
		Collection collection = new Collection
		{
			TitleAz = dto.TitleAz,
			TitleEn = dto.TitleEn,
			Image = imagePath,
			CreatedAt = DateTime.UtcNow
		};
		_context.Collections.Add(collection);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetByIdAsync(collection.Id)) ?? throw new Exception("Kolleksiya yaradıla bilmədi.");
	}

	public async Task<CollectionDto> UpdateAsync(int id, UpdateCollectionDto dto)
	{
		Collection collection = (await _context.Collections.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Kolleksiya tapılmadı: {id}");
		if (dto.Image != null)
		{
			if (!string.IsNullOrEmpty(collection.Image))
			{
				_fileService.DeleteImage(collection.Image);
			}
			Collection collection2 = collection;
			collection2.Image = await _fileService.SaveImageAsync(dto.Image, "collections");
		}
		collection.TitleAz = dto.TitleAz;
		collection.TitleEn = dto.TitleEn;
		collection.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetByIdAsync(collection.Id)) ?? throw new Exception("Kolleksiya yenilənə bilmədi.");
	}

	public async Task DeleteAsync(int id)
	{
		Collection collection = (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Collection>((IQueryable<Collection>)EntityFrameworkQueryableExtensions.Include<Collection, ICollection<Product>>((IQueryable<Collection>)_context.Collections, (Expression<Func<Collection, ICollection<Product>>>)((Collection c) => c.Products)), (Expression<Func<Collection, bool>>)((Collection c) => c.Id == id), default(CancellationToken))) ?? throw new KeyNotFoundException($"Kolleksiya tapılmadı: {id}");
		if (collection.Products.Any())
		{
			throw new InvalidOperationException("Bu kolleksiyaya aid məhsullar mövcuddur.");
		}
		if (!string.IsNullOrEmpty(collection.Image))
		{
			_fileService.DeleteImage(collection.Image);
		}
		_context.Collections.Remove(collection);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	private static CollectionDto MapToDto(Collection c)
	{
		return new CollectionDto
		{
			Id = c.Id,
			TitleAz = c.TitleAz,
			TitleEn = c.TitleEn,
			Image = c.Image,
			ProductCount = (c.Products?.Count ?? 0)
		};
	}
}
