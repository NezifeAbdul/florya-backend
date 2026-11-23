using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.BlogCategoryDtos;
using Florya.Application.DTOs.BlogDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class BlogService : IBlogService
{
	private readonly AppDbContext _context;

	private readonly IFileService _fileService;

	public BlogService(AppDbContext context, IFileService fileService)
	{
		_context = context;
		_fileService = fileService;
	}

	public async Task<IEnumerable<BlogListDto>> GetAllBlogsAsync(bool onlyPublished = false)
	{
		IQueryable<Blog> query = EntityFrameworkQueryableExtensions.AsNoTracking<Blog>((IQueryable<Blog>)EntityFrameworkQueryableExtensions.Include<Blog, BlogCategory>((IQueryable<Blog>)_context.Blogs, (Expression<Func<Blog, BlogCategory>>)((Blog b) => b.BlogCategory)));
		if (onlyPublished)
		{
			query = query.Where((Blog b) => b.IsPublished);
		}
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Blog>((IQueryable<Blog>)query.OrderByDescending((Blog b) => b.PublishedAt ?? b.CreatedAt), default(CancellationToken))).Select(MapToListDto);
	}

	public async Task<BlogDto?> GetBlogByIdAsync(int id)
	{
		Blog blog = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Blog>(EntityFrameworkQueryableExtensions.AsNoTracking<Blog>((IQueryable<Blog>)EntityFrameworkQueryableExtensions.Include<Blog, BlogCategory>((IQueryable<Blog>)_context.Blogs, (Expression<Func<Blog, BlogCategory>>)((Blog b) => b.BlogCategory))), (Expression<Func<Blog, bool>>)((Blog b) => b.Id == id), default(CancellationToken));
		return (blog == null) ? null : MapToDto(blog);
	}

	public async Task<BlogDto?> GetBlogBySlugAsync(string slug)
	{
		Blog blog = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Blog>(EntityFrameworkQueryableExtensions.AsNoTracking<Blog>((IQueryable<Blog>)EntityFrameworkQueryableExtensions.Include<Blog, BlogCategory>((IQueryable<Blog>)_context.Blogs, (Expression<Func<Blog, BlogCategory>>)((Blog b) => b.BlogCategory))), (Expression<Func<Blog, bool>>)((Blog b) => b.Slug == slug), default(CancellationToken));
		return (blog == null) ? null : MapToDto(blog);
	}

	public async Task<IEnumerable<BlogListDto>> GetBlogsByCategoryAsync(int categoryId)
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Blog>((IQueryable<Blog>)(from b in EntityFrameworkQueryableExtensions.AsNoTracking<Blog>((IQueryable<Blog>)EntityFrameworkQueryableExtensions.Include<Blog, BlogCategory>((IQueryable<Blog>)_context.Blogs, (Expression<Func<Blog, BlogCategory>>)((Blog b) => b.BlogCategory)))
			where b.BlogCategoryId == categoryId
			orderby b.PublishedAt ?? b.CreatedAt descending
			select b), default(CancellationToken))).Select(MapToListDto);
	}

	public async Task<BlogDto> CreateBlogAsync(CreateBlogDto dto)
	{
		if (!(await EntityFrameworkQueryableExtensions.AnyAsync<BlogCategory>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, bool>>)((BlogCategory c) => c.Id == dto.BlogCategoryId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Kateqoriya tapılmadı: {dto.BlogCategoryId}");
		}
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Blog>((IQueryable<Blog>)_context.Blogs, (Expression<Func<Blog, bool>>)((Blog b) => b.Slug == dto.Slug), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		string coverImagePath = string.Empty;
		if (dto.CoverImage != null)
		{
			coverImagePath = await _fileService.SaveImageAsync(dto.CoverImage, "blogs");
		}
		Blog blog = new Blog
		{
			TitleAz = dto.TitleAz,
			TitleEn = dto.TitleEn,
			Slug = dto.Slug,
			ExcerptAz = dto.ExcerptAz,
			ExcerptEn = dto.ExcerptEn,
			ContentAz = dto.ContentAz,
			ContentEn = dto.ContentEn,
			AuthorAz = dto.AuthorAz,
			AuthorEn = dto.AuthorEn,
			IsPublished = dto.IsPublished,
			PublishedAt = (dto.IsPublished ? new DateTime?(dto.PublishedAt ?? DateTime.UtcNow) : dto.PublishedAt),
			BlogCategoryId = dto.BlogCategoryId,
			CoverImage = coverImagePath,
			CreatedAt = DateTime.UtcNow
		};
		_context.Blogs.Add(blog);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetBlogByIdAsync(blog.Id)) ?? throw new Exception("Blog yaradıla bilmədi.");
	}

	public async Task<BlogDto> UpdateBlogAsync(int id, UpdateBlogDto dto)
	{
		Blog blog = (await _context.Blogs.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Blog tapılmadı: {id}");
		if (!(await EntityFrameworkQueryableExtensions.AnyAsync<BlogCategory>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, bool>>)((BlogCategory c) => c.Id == dto.BlogCategoryId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Kateqoriya tapılmadı: {dto.BlogCategoryId}");
		}
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Blog>((IQueryable<Blog>)_context.Blogs, (Expression<Func<Blog, bool>>)((Blog b) => b.Slug == dto.Slug && b.Id != id), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		if (dto.CoverImage != null)
		{
			if (!string.IsNullOrEmpty(blog.CoverImage))
			{
				_fileService.DeleteImage(blog.CoverImage);
			}
			Blog blog2 = blog;
			blog2.CoverImage = await _fileService.SaveImageAsync(dto.CoverImage, "blogs");
		}
		blog.TitleAz = dto.TitleAz;
		blog.TitleEn = dto.TitleEn;
		blog.Slug = dto.Slug;
		blog.ExcerptAz = dto.ExcerptAz;
		blog.ExcerptEn = dto.ExcerptEn;
		blog.ContentAz = dto.ContentAz;
		blog.ContentEn = dto.ContentEn;
		blog.AuthorAz = dto.AuthorAz;
		blog.AuthorEn = dto.AuthorEn;
		blog.IsPublished = dto.IsPublished;
		blog.PublishedAt = ((dto.IsPublished && !blog.PublishedAt.HasValue) ? new DateTime?(dto.PublishedAt ?? DateTime.UtcNow) : dto.PublishedAt);
		blog.BlogCategoryId = dto.BlogCategoryId;
		blog.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetBlogByIdAsync(blog.Id)) ?? throw new Exception("Blog yenilənə bilmədi.");
	}

	public async Task DeleteBlogAsync(int id)
	{
		Blog blog = (await _context.Blogs.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Blog tapılmadı: {id}");
		if (!string.IsNullOrEmpty(blog.CoverImage))
		{
			_fileService.DeleteImage(blog.CoverImage);
		}
		_context.Blogs.Remove(blog);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task PublishBlogAsync(int id)
	{
		Blog blog = (await _context.Blogs.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Blog tapılmadı: {id}");
		blog.IsPublished = true;
		Blog blog2 = blog;
		DateTime? publishedAt = blog2.PublishedAt;
		publishedAt.GetValueOrDefault();
		if (!publishedAt.HasValue)
		{
			DateTime utcNow = DateTime.UtcNow;
			blog2.PublishedAt = utcNow;
		}
		blog.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task UnpublishBlogAsync(int id)
	{
		Blog blog = (await _context.Blogs.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Blog tapılmadı: {id}");
		blog.IsPublished = false;
		blog.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task<IEnumerable<BlogCategoryDto>> GetAllCategoriesAsync()
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<BlogCategory>((IQueryable<BlogCategory>)(from c in EntityFrameworkQueryableExtensions.AsNoTracking<BlogCategory>((IQueryable<BlogCategory>)EntityFrameworkQueryableExtensions.Include<BlogCategory, ICollection<Blog>>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, ICollection<Blog>>>)((BlogCategory c) => c.Blogs)))
			orderby c.TitleAz
			select c), default(CancellationToken))).Select(MapToCategoryDto);
	}

	public async Task<BlogCategoryDto?> GetCategoryByIdAsync(int id)
	{
		BlogCategory category = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<BlogCategory>(EntityFrameworkQueryableExtensions.AsNoTracking<BlogCategory>((IQueryable<BlogCategory>)EntityFrameworkQueryableExtensions.Include<BlogCategory, ICollection<Blog>>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, ICollection<Blog>>>)((BlogCategory c) => c.Blogs))), (Expression<Func<BlogCategory, bool>>)((BlogCategory c) => c.Id == id), default(CancellationToken));
		return (category == null) ? null : MapToCategoryDto(category);
	}

	public async Task<BlogCategoryDto> CreateCategoryAsync(CreateBlogCategoryDto dto)
	{
		if (await EntityFrameworkQueryableExtensions.AnyAsync<BlogCategory>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, bool>>)((BlogCategory c) => c.Slug == dto.Slug), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		BlogCategory category = new BlogCategory
		{
			TitleAz = dto.TitleAz,
			TitleEn = dto.TitleEn,
			Slug = dto.Slug,
			CreatedAt = DateTime.UtcNow
		};
		_context.BlogCategories.Add(category);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetCategoryByIdAsync(category.Id)) ?? throw new Exception("Kateqoriya yaradıla bilmədi.");
	}

	public async Task<BlogCategoryDto> UpdateCategoryAsync(int id, UpdateBlogCategoryDto dto)
	{
		BlogCategory category = (await _context.BlogCategories.FindAsync(new object[1] { id })) ?? throw new KeyNotFoundException($"Kateqoriya tapılmadı: {id}");
		if (await EntityFrameworkQueryableExtensions.AnyAsync<BlogCategory>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, bool>>)((BlogCategory c) => c.Slug == dto.Slug && c.Id != id), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		category.TitleAz = dto.TitleAz;
		category.TitleEn = dto.TitleEn;
		category.Slug = dto.Slug;
		category.UpdatedAt = DateTime.UtcNow;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetCategoryByIdAsync(category.Id)) ?? throw new Exception("Kateqoriya yenilənə bilmədi.");
	}

	public async Task DeleteCategoryAsync(int id)
	{
		BlogCategory category = (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<BlogCategory>((IQueryable<BlogCategory>)EntityFrameworkQueryableExtensions.Include<BlogCategory, ICollection<Blog>>((IQueryable<BlogCategory>)_context.BlogCategories, (Expression<Func<BlogCategory, ICollection<Blog>>>)((BlogCategory c) => c.Blogs)), (Expression<Func<BlogCategory, bool>>)((BlogCategory c) => c.Id == id), default(CancellationToken))) ?? throw new KeyNotFoundException($"Kateqoriya tapılmadı: {id}");
		if (category.Blogs.Any())
		{
			throw new InvalidOperationException("Bu kateqoriyaya aid bloqlar mövcuddur. Əvvəlcə bloqları silin.");
		}
		_context.BlogCategories.Remove(category);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	private static BlogDto MapToDto(Blog blog)
	{
		return new BlogDto
		{
			Id = blog.Id,
			TitleAz = blog.TitleAz,
			TitleEn = blog.TitleEn,
			Slug = blog.Slug,
			ExcerptAz = blog.ExcerptAz,
			ExcerptEn = blog.ExcerptEn,
			ContentAz = blog.ContentAz,
			ContentEn = blog.ContentEn,
			CoverImage = blog.CoverImage,
			AuthorAz = blog.AuthorAz,
			AuthorEn = blog.AuthorEn,
			IsPublished = blog.IsPublished,
			PublishedAt = blog.PublishedAt,
			CreatedAt = blog.CreatedAt,
			BlogCategoryId = blog.BlogCategoryId,
			CategoryTitleAz = (blog.BlogCategory?.TitleAz ?? string.Empty),
			CategoryTitleEn = (blog.BlogCategory?.TitleEn ?? string.Empty)
		};
	}

	private static BlogListDto MapToListDto(Blog blog)
	{
		return new BlogListDto
		{
			Id = blog.Id,
			TitleAz = blog.TitleAz,
			TitleEn = blog.TitleEn,
			Slug = blog.Slug,
			ExcerptAz = blog.ExcerptAz,
			ExcerptEn = blog.ExcerptEn,
			CoverImage = blog.CoverImage,
			AuthorAz = blog.AuthorAz,
			AuthorEn = blog.AuthorEn,
			IsPublished = blog.IsPublished,
			PublishedAt = blog.PublishedAt,
			BlogCategoryId = blog.BlogCategoryId,
			CategoryTitleAz = (blog.BlogCategory?.TitleAz ?? string.Empty),
			CategoryTitleEn = (blog.BlogCategory?.TitleEn ?? string.Empty)
		};
	}

	private static BlogCategoryDto MapToCategoryDto(BlogCategory category)
	{
		return new BlogCategoryDto
		{
			Id = category.Id,
			TitleAz = category.TitleAz,
			TitleEn = category.TitleEn,
			Slug = category.Slug,
			BlogCount = (category.Blogs?.Count ?? 0)
		};
	}
}
