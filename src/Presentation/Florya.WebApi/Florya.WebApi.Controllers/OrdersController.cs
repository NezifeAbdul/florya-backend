using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Florya.Domain.Entities;
using Florya.Persistence.Contexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Florya.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
	private readonly AppDbContext _context;

	public OrdersController(AppDbContext context)
	{
		_context = context;
	}

	private static object ToDto(Order o)
	{
		return new
		{
			Id = o.Id,
			CustomerName = o.FirstName + " " + o.LastName,
			Email = o.Email,
			Phone = o.Phone,
			Address = o.Address,
			City = o.City,
			Country = o.Country,
			PostalCode = o.PostalCode,
			TotalPrice = o.TotalPrice,
			Status = o.Status,
			CreatedAt = o.CreatedAt,
			Items = o.Items.Select((OrderItem i) => new { i.Id, i.ProductId, i.ProductTitle, i.UnitPrice, i.Quantity, i.SelectedSize, i.SelectedColor })
		};
	}

	[HttpPost]
	[Authorize]
	public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier") ?? User.FindFirstValue("sub");
		if (userId == null)
		{
			return Unauthorized();
		}
		List<int> ids = dto.Items.Select((CreateOrderItemDto i) => i.ProductId).Distinct().ToList();
		List<Product> products = await EntityFrameworkQueryableExtensions.ToListAsync<Product>(((IQueryable<Product>)_context.Products).Where((Product p) => ids.Contains(p.Id) && p.IsActive), default(CancellationToken));
		Order order = new Order
		{
			AppUserId = userId,
			FirstName = dto.FirstName.Trim(),
			LastName = dto.LastName.Trim(),
			Email = dto.Email.Trim(),
			Phone = dto.Phone?.Trim(),
			Address = dto.Address.Trim(),
			City = dto.City.Trim(),
			Country = dto.Country.Trim(),
			PostalCode = dto.PostalCode?.Trim()
		};
		foreach (CreateOrderItemDto line in dto.Items)
		{
			Product product = products.FirstOrDefault((Product p) => p.Id == line.ProductId);
			if (product == null)
			{
				return BadRequest($"Məhsul tapılmadı (id: {line.ProductId})");
			}
			if (product.Stock < line.Quantity)
			{
				return BadRequest("\"" + product.TitleEn + "\" üçün stok kifayət deyil");
			}
			decimal unitPrice = ((product.DiscountPrice.HasValue && product.DiscountPrice < (decimal?)product.Price) ? product.DiscountPrice.Value : product.Price);
			product.Stock -= line.Quantity;
			order.Items.Add(new OrderItem
			{
				ProductId = product.Id,
				ProductTitle = product.TitleEn,
				UnitPrice = unitPrice,
				Quantity = line.Quantity,
				SelectedSize = line.SelectedSize,
				SelectedColor = line.SelectedColor
			});
		}
		order.TotalPrice = order.Items.Sum((OrderItem i) => i.UnitPrice * (decimal)i.Quantity);
		_context.Orders.Add(order);
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return Ok(new { order.Id, order.TotalPrice });
	}

	[HttpGet("my")]
	[Authorize]
	public async Task<IActionResult> GetMine()
	{
		string userId = User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier") ?? User.FindFirstValue("sub");
		return Ok((await EntityFrameworkQueryableExtensions.ToListAsync<Order>((IQueryable<Order>)(from o in (IQueryable<Order>)EntityFrameworkQueryableExtensions.Include<Order, List<OrderItem>>(EntityFrameworkQueryableExtensions.AsNoTracking<Order>((IQueryable<Order>)_context.Orders), (Expression<Func<Order, List<OrderItem>>>)((Order o) => o.Items))
			where o.AppUserId == userId
			orderby o.CreatedAt descending
			select o), default(CancellationToken))).Select(ToDto));
	}

	[HttpGet]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> GetAll()
	{
		return Ok((await EntityFrameworkQueryableExtensions.ToListAsync<Order>((IQueryable<Order>)((IQueryable<Order>)EntityFrameworkQueryableExtensions.Include<Order, List<OrderItem>>(EntityFrameworkQueryableExtensions.AsNoTracking<Order>((IQueryable<Order>)_context.Orders), (Expression<Func<Order, List<OrderItem>>>)((Order o) => o.Items))).OrderByDescending((Order o) => o.CreatedAt), default(CancellationToken))).Select(ToDto));
	}

	[HttpPatch("{id:int}/status")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> SetStatus(int id, [FromQuery] string status)
	{
		if (!OrderStatus.All.Contains(status))
		{
			return BadRequest("Yanlış status");
		}
		Order order = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Order>((IQueryable<Order>)EntityFrameworkQueryableExtensions.Include<Order, List<OrderItem>>((IQueryable<Order>)_context.Orders, (Expression<Func<Order, List<OrderItem>>>)((Order o) => o.Items)), (Expression<Func<Order, bool>>)((Order o) => o.Id == id), default(CancellationToken));
		if (order == null)
		{
			return NotFound();
		}
		if (status == "Cancelled" && order.Status != "Cancelled")
		{
			List<int> ids = order.Items.Select((OrderItem i) => i.ProductId).ToList();
			List<Product> products = await EntityFrameworkQueryableExtensions.ToListAsync<Product>(((IQueryable<Product>)_context.Products).Where((Product p) => ids.Contains(p.Id)), default(CancellationToken));
			foreach (OrderItem item in order.Items)
			{
				Product product = products.FirstOrDefault((Product p) => p.Id == item.ProductId);
				if (product != null)
				{
					product.Stock += item.Quantity;
				}
			}
		}
		order.Status = status;
		await ((DbContext)_context).SaveChangesAsync(default(CancellationToken));
		return NoContent();
	}
}
