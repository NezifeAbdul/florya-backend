using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Florya.Application.DTOs.BasketDtos;
using Florya.Application.Services;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Florya.Persistence.Services;

public class BasketService : IBasketService
{
	private readonly AppDbContext _context;

	private const string ImageFolder = "products";

	public BasketService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<BasketDto> GetBasketAsync(string userId)
	{
		return MapToDto(await GetOrCreateBasketAsync(userId));
	}

	public async Task<BasketDto> AddItemAsync(string userId, AddBasketItemDto dto)
	{
		Product product = (await _context.Products.FindAsync(new object[1] { dto.ProductId })) ?? throw new KeyNotFoundException($"Məhsul tapılmadı: {dto.ProductId}");
		if (!product.IsActive)
		{
			throw new InvalidOperationException("Bu məhsul satışda deyil.");
		}
		if (product.Stock < dto.Quantity)
		{
			throw new InvalidOperationException($"Kifayət qədər stok yoxdur. Mövcud stok: {product.Stock}");
		}
		Basket basket = await GetOrCreateBasketAsync(userId);
		BasketItem existingItem = basket.Items.FirstOrDefault((BasketItem i) => i.ProductId == dto.ProductId && i.SelectedSize == dto.SelectedSize && i.SelectedColor == dto.SelectedColor);
		if (existingItem != null)
		{
			int newQuantity = existingItem.Quantity + dto.Quantity;
			if (product.Stock < newQuantity)
			{
				throw new InvalidOperationException($"Kifayət qədər stok yoxdur. Mövcud stok: {product.Stock}");
			}
			existingItem.Quantity = newQuantity;
		}
		else
		{
			basket.Items.Add(new BasketItem
			{
				ProductId = dto.ProductId,
				Quantity = dto.Quantity,
				SelectedSize = dto.SelectedSize,
				SelectedColor = dto.SelectedColor,
				UnitPrice = (product.DiscountPrice ?? product.Price),
				CreatedAt = DateTime.UtcNow
			});
		}
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return await GetBasketAsync(userId);
	}

	public async Task<BasketDto> UpdateItemAsync(string userId, int itemId, UpdateBasketItemDto dto)
	{
		BasketItem item = (await GetOrCreateBasketAsync(userId)).Items.FirstOrDefault((BasketItem i) => i.Id == itemId) ?? throw new KeyNotFoundException("Səbət elementi tapılmadı.");
		Product product = await _context.Products.FindAsync(new object[1] { item.ProductId });
		if (product != null && product.Stock < dto.Quantity)
		{
			throw new InvalidOperationException($"Kifayət qədər stok yoxdur. Mövcud stok: {product.Stock}");
		}
		item.Quantity = dto.Quantity;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return await GetBasketAsync(userId);
	}

	public async Task<BasketDto> RemoveItemAsync(string userId, int itemId)
	{
		Basket basket = await GetOrCreateBasketAsync(userId);
		BasketItem item = basket.Items.FirstOrDefault((BasketItem i) => i.Id == itemId) ?? throw new KeyNotFoundException("Səbət elementi tapılmadı.");
		basket.Items.Remove(item);
		((DbContext)_context).Set<BasketItem>().Remove(item);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return await GetBasketAsync(userId);
	}

	public async Task ClearBasketAsync(string userId)
	{
		Basket basket = await GetOrCreateBasketAsync(userId);
		((DbContext)_context).Set<BasketItem>().RemoveRange((IEnumerable<BasketItem>)basket.Items);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
	}

	private async Task<Basket> GetOrCreateBasketAsync(string userId)
	{
		Basket basket = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Basket>((IQueryable<Basket>)EntityFrameworkQueryableExtensions.ThenInclude<Basket, Product, ICollection<Image>>(EntityFrameworkQueryableExtensions.ThenInclude<Basket, BasketItem, Product>((IIncludableQueryable<Basket, IEnumerable<BasketItem>>)(object)EntityFrameworkQueryableExtensions.Include<Basket, ICollection<BasketItem>>((IQueryable<Basket>)((DbContext)_context).Set<Basket>(), (Expression<Func<Basket, ICollection<BasketItem>>>)((Basket b) => b.Items)), (Expression<Func<BasketItem, Product>>)((BasketItem i) => i.Product)), (Expression<Func<Product, ICollection<Image>>>)((Product p) => p.Images)), (Expression<Func<Basket, bool>>)((Basket b) => b.AppUserId == userId), default(CancellationToken));
		if (basket != null)
		{
			return basket;
		}
		basket = new Basket
		{
			AppUserId = userId,
			CreatedAt = DateTime.UtcNow
		};
		((DbContext)_context).Set<Basket>().Add(basket);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return basket;
	}

	private static BasketDto MapToDto(Basket basket)
	{
		return new BasketDto
		{
			Id = basket.Id,
			Items = basket.Items.Select((BasketItem i) => new BasketItemDto
			{
				Id = i.Id,
				ProductId = i.ProductId,
				ProductTitleAz = i.Product.TitleAz,
				ProductTitleEn = i.Product.TitleEn,
				Slug = i.Product.Slug,
				ProductImage = BuildPrimaryImageUrl(i.Product),
				UnitPrice = i.UnitPrice,
				Quantity = i.Quantity,
				SelectedSize = i.SelectedSize,
				SelectedColor = i.SelectedColor,
				AvailableStock = i.Product.Stock
			}).ToList()
		};
	}

	private static string? BuildPrimaryImageUrl(Product product)
	{
		Image image = product.Images.FirstOrDefault((Image im) => im.IsPrimary) ?? product.Images.FirstOrDefault();
		return (image == null) ? null : ("/images/products/" + image.FileName);
	}
}
