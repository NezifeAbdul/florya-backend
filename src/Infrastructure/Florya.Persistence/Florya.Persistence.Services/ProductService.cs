using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.Common;
using Florya.Application.DTOs.ImagesDtos;
using Florya.Application.DTOs.ProductLDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class ProductService : IProductService
{
	private readonly AppDbContext _context;

	private readonly IFileService _fileService;

	private const string ImageFolder = "products";

	public ProductService(AppDbContext context, IFileService fileService)
	{
		_context = context;
		_fileService = fileService;
	}

	public async Task<PagedResultDto<ProductListDto>> GetAllAsync(ProductFilterDto filter, bool onlyActive = false)
	{
		IQueryable<Product> query = EntityFrameworkQueryableExtensions.AsNoTracking<Product>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Review>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Image>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, Category>((IQueryable<Product>)_context.Products, (Expression<Func<Product, Category>>)((Product p) => p.Category)), (Expression<Func<Product, ICollection<Image>>>)((Product p) => p.Images)), (Expression<Func<Product, ICollection<Review>>>)((Product p) => p.Reviews))).AsQueryable();
		if (onlyActive)
		{
			query = query.Where((Product p) => p.IsActive);
		}
		if (filter.CategoryId.HasValue)
		{
			query = query.Where((Product p) => (int?)p.CategoryId == filter.CategoryId);
		}
		if (filter.CollectionId.HasValue)
		{
			query = query.Where((Product p) => p.CollectionId == filter.CollectionId);
		}
		if (filter.MinPrice.HasValue)
		{
			query = query.Where((Product p) => (decimal?)(p.DiscountPrice ?? p.Price) >= filter.MinPrice);
		}
		if (filter.MaxPrice.HasValue)
		{
			query = query.Where((Product p) => (decimal?)(p.DiscountPrice ?? p.Price) <= filter.MaxPrice);
		}
		if (!string.IsNullOrWhiteSpace(filter.Size))
		{
			query = query.Where((Product p) => p.Sizes != null && p.Sizes.Contains(filter.Size));
		}
		if (!string.IsNullOrWhiteSpace(filter.Color))
		{
			query = query.Where((Product p) => p.Colors != null && p.Colors.Contains(filter.Color));
		}
		if (filter.IsFeatured.HasValue)
		{
			query = query.Where((Product p) => (bool?)p.IsFeatured == filter.IsFeatured);
		}
		if (!string.IsNullOrWhiteSpace(filter.Search))
		{
			string search = filter.Search.Trim();
			query = query.Where((Product p) => p.TitleAz.Contains(search) || p.TitleEn.Contains(search));
		}
		string sortBy = filter.SortBy;
		if (1 == 0)
		{
		}
		IOrderedQueryable<Product> orderedQueryable = sortBy switch
		{
			"price_asc" => query.OrderBy((Product p) => p.DiscountPrice ?? p.Price), 
			"price_desc" => query.OrderByDescending((Product p) => p.DiscountPrice ?? p.Price), 
			"rating" => query.OrderByDescending((Product p) => p.Reviews.Any() ? p.Reviews.Average((Review r) => r.Rating) : 0.0), 
			_ => query.OrderByDescending((Product p) => p.CreatedAt), 
		};
		if (1 == 0)
		{
		}
		query = orderedQueryable;
		int totalCount = await EntityFrameworkQueryableExtensions.CountAsync<Product>(query, default(CancellationToken));
		List<Product> products = await EntityFrameworkQueryableExtensions.ToListAsync<Product>(query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize), default(CancellationToken));
		PagedResultDto<ProductListDto> pagedResultDto = new PagedResultDto<ProductListDto>();
		pagedResultDto.Items = products.Select(MapToListDto).ToList();
		pagedResultDto.TotalCount = totalCount;
		pagedResultDto.Page = filter.Page;
		pagedResultDto.PageSize = filter.PageSize;
		return pagedResultDto;
	}

	public async Task<ProductDto?> GetByIdAsync(int id)
	{
		Product product = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Product>(EntityFrameworkQueryableExtensions.AsNoTracking<Product>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Review>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, IOrderedEnumerable<Image>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, Collection>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, Category>((IQueryable<Product>)_context.Products, (Expression<Func<Product, Category>>)((Product p) => p.Category)), (Expression<Func<Product, Collection>>)((Product p) => p.Collection)), (Expression<Func<Product, IOrderedEnumerable<Image>>>)((Product p) => p.Images.OrderBy((Image i) => i.DisplayOrder))), (Expression<Func<Product, ICollection<Review>>>)((Product p) => p.Reviews))), (Expression<Func<Product, bool>>)((Product p) => p.Id == id), default(CancellationToken));
		return (product == null) ? null : MapToDto(product);
	}

	public async Task<ProductDto?> GetBySlugAsync(string slug)
	{
		Product product = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Product>(EntityFrameworkQueryableExtensions.AsNoTracking<Product>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Review>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, IOrderedEnumerable<Image>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, Collection>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, Category>((IQueryable<Product>)_context.Products, (Expression<Func<Product, Category>>)((Product p) => p.Category)), (Expression<Func<Product, Collection>>)((Product p) => p.Collection)), (Expression<Func<Product, IOrderedEnumerable<Image>>>)((Product p) => p.Images.OrderBy((Image i) => i.DisplayOrder))), (Expression<Func<Product, ICollection<Review>>>)((Product p) => p.Reviews))), (Expression<Func<Product, bool>>)((Product p) => p.Slug == slug), default(CancellationToken));
		return (product == null) ? null : MapToDto(product);
	}

	public async Task<IEnumerable<ProductListDto>> GetFeaturedAsync(int count = 8)
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Product>((from p in EntityFrameworkQueryableExtensions.AsNoTracking<Product>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Review>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Image>>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, Category>((IQueryable<Product>)_context.Products, (Expression<Func<Product, Category>>)((Product p) => p.Category)), (Expression<Func<Product, ICollection<Image>>>)((Product p) => p.Images)), (Expression<Func<Product, ICollection<Review>>>)((Product p) => p.Reviews)))
			where p.IsActive && p.IsFeatured
			orderby p.CreatedAt descending
			select p).Take(count), default(CancellationToken))).Select(MapToListDto);
	}

	public async Task<ProductDto> CreateAsync(CreateProductDto dto)
	{
		if (!(await EntityFrameworkQueryableExtensions.AnyAsync<Category>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, bool>>)((Category c) => c.Id == dto.CategoryId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Kateqoriya tapılmadı: {dto.CategoryId}");
		}
		if (dto.CollectionId.HasValue && !(await EntityFrameworkQueryableExtensions.AnyAsync<Collection>((IQueryable<Collection>)_context.Collections, (Expression<Func<Collection, bool>>)((Collection c) => (int?)c.Id == dto.CollectionId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Kolleksiya tapılmadı: {dto.CollectionId}");
		}
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Product>((IQueryable<Product>)_context.Products, (Expression<Func<Product, bool>>)((Product p) => p.Slug == dto.Slug), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		Product product = new Product
		{
			TitleAz = dto.TitleAz,
			TitleEn = dto.TitleEn,
			Slug = dto.Slug,
			Price = dto.Price,
			DiscountPrice = dto.DiscountPrice,
			Sizes = ((dto.Sizes.Count > 0) ? string.Join(",", dto.Sizes) : null),
			Colors = ((dto.Colors.Count > 0) ? string.Join(",", dto.Colors) : null),
			Stock = dto.Stock,
			IsActive = dto.IsActive,
			IsFeatured = dto.IsFeatured,
			CategoryId = dto.CategoryId,
			CollectionId = dto.CollectionId,
			CreatedAt = DateTime.UtcNow
		};
		for (int i = 0; i < dto.Images.Count; i++)
		{
			string fileName = await _fileService.SaveImageAsync(dto.Images[i], "products");
			product.Images.Add(new Image
			{
				FileName = fileName,
				DisplayOrder = i,
				IsPrimary = (i == dto.PrimaryImageIndex),
				IsHover = (dto.HoverImageIndex.HasValue && i == dto.HoverImageIndex.Value),
				CreatedAt = DateTime.UtcNow
			});
		}
		if (!dto.HoverImageIndex.HasValue && dto.Images.Count > 1)
		{
			Image secondImage = product.Images.FirstOrDefault((Image im) => im.DisplayOrder == 1);
			if (secondImage != null)
			{
				secondImage.IsHover = true;
			}
		}
		_context.Products.Add(product);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetByIdAsync(product.Id)) ?? throw new Exception("Məhsul yaradıla bilmədi.");
	}

	public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
	{
		Product product = (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Product>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Image>>((IQueryable<Product>)_context.Products, (Expression<Func<Product, ICollection<Image>>>)((Product p) => p.Images)), (Expression<Func<Product, bool>>)((Product p) => p.Id == id), default(CancellationToken))) ?? throw new KeyNotFoundException($"Məhsul tapılmadı: {id}");
		if (!(await EntityFrameworkQueryableExtensions.AnyAsync<Category>((IQueryable<Category>)_context.Categories, (Expression<Func<Category, bool>>)((Category c) => c.Id == dto.CategoryId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Kateqoriya tapılmadı: {dto.CategoryId}");
		}
		if (dto.CollectionId.HasValue && !(await EntityFrameworkQueryableExtensions.AnyAsync<Collection>((IQueryable<Collection>)_context.Collections, (Expression<Func<Collection, bool>>)((Collection c) => (int?)c.Id == dto.CollectionId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Kolleksiya tapılmadı: {dto.CollectionId}");
		}
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Product>((IQueryable<Product>)_context.Products, (Expression<Func<Product, bool>>)((Product p) => p.Slug == dto.Slug && p.Id != id), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu slug artıq mövcuddur: " + dto.Slug);
		}
		product.TitleAz = dto.TitleAz;
		product.TitleEn = dto.TitleEn;
		product.Slug = dto.Slug;
		product.Price = dto.Price;
		product.DiscountPrice = dto.DiscountPrice;
		product.Sizes = ((dto.Sizes.Count > 0) ? string.Join(",", dto.Sizes) : null);
		product.Colors = ((dto.Colors.Count > 0) ? string.Join(",", dto.Colors) : null);
		product.Stock = dto.Stock;
		product.IsActive = dto.IsActive;
		product.IsFeatured = dto.IsFeatured;
		product.CategoryId = dto.CategoryId;
		product.CollectionId = dto.CollectionId;
		product.UpdatedAt = DateTime.UtcNow;
		List<IFormFile> newImages = dto.NewImages;
		if (newImages != null && newImages.Count > 0)
		{
			int maxOrder = ((product.Images.Count > 0) ? product.Images.Max((Image image) => image.DisplayOrder) : (-1));
			for (int i = 0; i < dto.NewImages.Count; i++)
			{
				string fileName = await _fileService.SaveImageAsync(dto.NewImages[i], "products");
				product.Images.Add(new Image
				{
					FileName = fileName,
					DisplayOrder = maxOrder + i + 1,
					IsPrimary = false,
					IsHover = false,
					CreatedAt = DateTime.UtcNow
				});
			}
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return (await GetByIdAsync(product.Id)) ?? throw new Exception("Məhsul yenilənə bilmədi.");
	}

	public async Task DeleteAsync(int id)
	{
		Product product = (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Product>((IQueryable<Product>)EntityFrameworkQueryableExtensions.Include<Product, ICollection<Image>>((IQueryable<Product>)_context.Products, (Expression<Func<Product, ICollection<Image>>>)((Product p) => p.Images)), (Expression<Func<Product, bool>>)((Product p) => p.Id == id), default(CancellationToken))) ?? throw new KeyNotFoundException($"Məhsul tapılmadı: {id}");
		foreach (Image image in product.Images)
		{
			_fileService.DeleteImage("/images/products/" + image.FileName);
		}
		_context.Products.Remove(product);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task DeleteImageAsync(int productId, int imageId)
	{
		Image image = (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Image>((IQueryable<Image>)((DbContext)_context).Set<Image>(), (Expression<Func<Image, bool>>)((Image i) => i.Id == imageId && i.ProductId == productId), default(CancellationToken))) ?? throw new KeyNotFoundException("Şəkil tapılmadı.");
		if (await EntityFrameworkQueryableExtensions.CountAsync<Image>((IQueryable<Image>)((DbContext)_context).Set<Image>(), (Expression<Func<Image, bool>>)((Image i) => i.ProductId == productId), default(CancellationToken)) <= 1)
		{
			throw new InvalidOperationException("Məhsulun ən azı 1 şəkli olmalıdır.");
		}
		_fileService.DeleteImage("/images/products/" + image.FileName);
		((DbContext)_context).Set<Image>().Remove(image);
		if (image.IsPrimary)
		{
			Image newPrimary = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Image>((IQueryable<Image>)(from i in (IQueryable<Image>)((DbContext)_context).Set<Image>()
				where i.ProductId == productId && i.Id != imageId
				orderby i.DisplayOrder
				select i), default(CancellationToken));
			if (newPrimary != null)
			{
				newPrimary.IsPrimary = true;
			}
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task SetPrimaryImageAsync(int productId, int imageId)
	{
		List<Image> images = await EntityFrameworkQueryableExtensions.ToListAsync<Image>(((IQueryable<Image>)((DbContext)_context).Set<Image>()).Where((Image i) => i.ProductId == productId), default(CancellationToken));
		if (images.FirstOrDefault((Image i) => i.Id == imageId) == null)
		{
			throw new KeyNotFoundException("Şəkil tapılmadı.");
		}
		foreach (Image img in images)
		{
			img.IsPrimary = img.Id == imageId;
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task SetHoverImageAsync(int productId, int imageId)
	{
		List<Image> images = await EntityFrameworkQueryableExtensions.ToListAsync<Image>(((IQueryable<Image>)((DbContext)_context).Set<Image>()).Where((Image i) => i.ProductId == productId), default(CancellationToken));
		if (images.FirstOrDefault((Image i) => i.Id == imageId) == null)
		{
			throw new KeyNotFoundException("Şəkil tapılmadı.");
		}
		foreach (Image img in images)
		{
			img.IsHover = img.Id == imageId;
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	public async Task ReorderImagesAsync(int productId, ReorderImagesDto dto)
	{
		List<Image> images = await EntityFrameworkQueryableExtensions.ToListAsync<Image>(((IQueryable<Image>)((DbContext)_context).Set<Image>()).Where((Image i) => i.ProductId == productId), default(CancellationToken));
		foreach (ImageOrderItem item in dto.Items)
		{
			Image image = images.FirstOrDefault((Image i) => i.Id == item.ImageId);
			if (image != null)
			{
				image.DisplayOrder = item.DisplayOrder;
			}
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	private static ProductListDto MapToListDto(Product p)
	{
		return new ProductListDto
		{
			Id = p.Id,
			TitleAz = p.TitleAz,
			TitleEn = p.TitleEn,
			Slug = p.Slug,
			Price = p.Price,
			DiscountPrice = p.DiscountPrice,
			PrimaryImage = BuildImageUrl(p.Images.FirstOrDefault((Image i) => i.IsPrimary) ?? p.Images.FirstOrDefault()),
			HoverImage = BuildImageUrl(p.Images.FirstOrDefault((Image i) => i.IsHover)),
			IsActive = p.IsActive,
			IsFeatured = p.IsFeatured,
			Stock = p.Stock,
			CategoryTitleAz = (p.Category?.TitleAz ?? string.Empty),
			CategoryTitleEn = (p.Category?.TitleEn ?? string.Empty),
			AverageRating = ((p.Reviews.Count > 0) ? Math.Round(p.Reviews.Average((Review r) => r.Rating), 1) : 0.0),
			ReviewCount = p.Reviews.Count
		};
	}

	private static ProductDto MapToDto(Product p)
	{
		return new ProductDto
		{
			Id = p.Id,
			TitleAz = p.TitleAz,
			TitleEn = p.TitleEn,
			Slug = p.Slug,
			Price = p.Price,
			DiscountPrice = p.DiscountPrice,
			Sizes = (string.IsNullOrEmpty(p.Sizes) ? new List<string>() : p.Sizes.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()),
			Colors = (string.IsNullOrEmpty(p.Colors) ? new List<string>() : p.Colors.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()),
			Stock = p.Stock,
			IsActive = p.IsActive,
			IsFeatured = p.IsFeatured,
			CategoryId = p.CategoryId,
			CategoryTitleAz = (p.Category?.TitleAz ?? string.Empty),
			CategoryTitleEn = (p.Category?.TitleEn ?? string.Empty),
			CollectionId = p.CollectionId,
			CollectionTitleAz = p.Collection?.TitleAz,
			CollectionTitleEn = p.Collection?.TitleEn,
			Images = (from i in p.Images
				orderby i.DisplayOrder
				select new ProductImageDto
				{
					Id = i.Id,
					Url = (BuildImageUrl(i) ?? string.Empty),
					DisplayOrder = i.DisplayOrder,
					IsPrimary = i.IsPrimary,
					IsHover = i.IsHover
				}).ToList(),
			AverageRating = ((p.Reviews.Count > 0) ? Math.Round(p.Reviews.Average((Review r) => r.Rating), 1) : 0.0),
			ReviewCount = p.Reviews.Count,
			CreatedAt = p.CreatedAt
		};
	}

	private static string? BuildImageUrl(Image? image)
	{
		return (image == null) ? null : ("/images/products/" + image.FileName);
	}
}
