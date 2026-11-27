using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.ReviewDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Florya.Persistence.Services;

public class ReviewService : IReviewService
{
	private readonly AppDbContext _context;

	public ReviewService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<ReviewDto>> GetByProductIdAsync(int productId)
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Review>((IQueryable<Review>)(from r in EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)EntityFrameworkQueryableExtensions.Include<Review, AppUser>((IQueryable<Review>)((DbContext)_context).Set<Review>(), (Expression<Func<Review, AppUser>>)((Review r) => r.AppUser)))
			where r.ProductId == productId
			orderby r.CreatedAt descending
			select r), default(CancellationToken))).Select(MapToDto);
	}

	public async Task<IEnumerable<ReviewDto>> GetLatestAsync(int count)
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync<Review>((from r in EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)EntityFrameworkQueryableExtensions.Include<Review, AppUser>((IQueryable<Review>)((DbContext)_context).Set<Review>(), (Expression<Func<Review, AppUser>>)((Review r) => r.AppUser)))
			orderby r.CreatedAt descending
			select r).Take(count), default(CancellationToken))).Select(MapToDto);
	}

	public async Task<ReviewDto> CreateAsync(string userId, CreateReviewDto dto)
	{
		if (!(await EntityFrameworkQueryableExtensions.AnyAsync<Product>((IQueryable<Product>)_context.Products, (Expression<Func<Product, bool>>)((Product p) => p.Id == dto.ProductId), default(CancellationToken))))
		{
			throw new KeyNotFoundException($"Məhsul tapılmadı: {dto.ProductId}");
		}
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Review>((IQueryable<Review>)((DbContext)_context).Set<Review>(), (Expression<Func<Review, bool>>)((Review r) => r.ProductId == dto.ProductId && r.AppUserId == userId), default(CancellationToken)))
		{
			throw new InvalidOperationException("Bu məhsula artıq rəy yazmısınız.");
		}
		Review review = new Review
		{
			ProductId = dto.ProductId,
			AppUserId = userId,
			Rating = dto.Rating,
			Comment = dto.Comment,
			CreatedAt = DateTime.UtcNow
		};
		((DbContext)_context).Set<Review>().Add(review);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return MapToDto(await EntityFrameworkQueryableExtensions.FirstAsync<Review>((IQueryable<Review>)EntityFrameworkQueryableExtensions.Include<Review, AppUser>((IQueryable<Review>)((DbContext)_context).Set<Review>(), (Expression<Func<Review, AppUser>>)((Review r) => r.AppUser)), (Expression<Func<Review, bool>>)((Review r) => r.Id == review.Id), default(CancellationToken)));
	}

	public async Task DeleteAsync(int reviewId, string userId, bool isAdmin = false)
	{
		Review review = (await ((DbContext)_context).Set<Review>().FindAsync(new object[1] { reviewId })) ?? throw new KeyNotFoundException("Rəy tapılmadı.");
		if (review.AppUserId != userId && !isAdmin)
		{
			throw new UnauthorizedAccessException("Bu rəyi silmək icazəniz yoxdur.");
		}
		((DbContext)_context).Set<Review>().Remove(review);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	private static ReviewDto MapToDto(Review r)
	{
		return new ReviewDto
		{
			Id = r.Id,
			Rating = r.Rating,
			Comment = r.Comment,
			UserFullName = ((r.AppUser != null) ? (r.AppUser.FirstName + " " + r.AppUser.LastName) : "İstifadəçi"),
			AppUserId = r.AppUserId,
			CreatedAt = r.CreatedAt
		};
	}
}
