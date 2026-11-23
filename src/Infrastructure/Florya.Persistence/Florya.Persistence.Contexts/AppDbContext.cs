using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Florya.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Florya.Persistence.Contexts;

public class AppDbContext : IdentityDbContext<AppUser>
{
	public DbSet<Product> Products => ((DbContext)this).Set<Product>();

	public DbSet<Category> Categories => ((DbContext)this).Set<Category>();

	public DbSet<Collection> Collections => ((DbContext)this).Set<Collection>();

	public DbSet<Image> Images => ((DbContext)this).Set<Image>();

	public DbSet<Review> Reviews => ((DbContext)this).Set<Review>();

	public DbSet<Basket> Baskets => ((DbContext)this).Set<Basket>();

	public DbSet<BasketItem> BasketItems => ((DbContext)this).Set<BasketItem>();

	public DbSet<Blog> Blogs => ((DbContext)this).Set<Blog>();

	public DbSet<BlogCategory> BlogCategories => ((DbContext)this).Set<BlogCategory>();

	public DbSet<Faq> Faqs { get; set; }

	public DbSet<FaqCategory> FaqCategories => ((DbContext)this).Set<FaqCategory>();

	public DbSet<RefreshToken> RefreshTokens => ((DbContext)this).Set<RefreshToken>();

	public DbSet<Order> Orders => ((DbContext)this).Set<Order>();

	public DbSet<OrderItem> OrderItems => ((DbContext)this).Set<OrderItem>();

	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base((DbContextOptions)(object)options)
	{
	}

	protected override void OnModelCreating(ModelBuilder builder)
	{
		((IdentityDbContext<AppUser, IdentityRole, string, IdentityUserClaim<string>, IdentityUserRole<string>, IdentityUserLogin<string>, IdentityRoleClaim<string>, IdentityUserToken<string>, IdentityUserPasskey<string>>)(object)this).OnModelCreating(builder);
		builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly, (Func<Type, bool>)null);
		builder.Entity<Basket>().HasIndex((Expression<Func<Basket, object>>)((Basket b) => b.AppUserId)).IsUnique(true);
		builder.Entity<BasketItem>().Property<decimal>((Expression<Func<BasketItem, decimal>>)((BasketItem b) => b.UnitPrice)).HasPrecision(18, 2);
		builder.Entity<BasketItem>().HasOne<Basket>((Expression<Func<BasketItem, Basket>>)((BasketItem bi) => bi.Basket)).WithMany((Expression<Func<Basket, IEnumerable<BasketItem>>>)((Basket b) => b.Items))
			.OnDelete((DeleteBehavior)3);
		builder.Entity<BasketItem>().HasOne<Product>((Expression<Func<BasketItem, Product>>)((BasketItem bi) => bi.Product)).WithMany((string)null)
			.OnDelete((DeleteBehavior)1);
	}

	public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		IEnumerable<EntityEntry<BaseEntity>> entries = ((DbContext)this).ChangeTracker.Entries<BaseEntity>();
		foreach (EntityEntry<BaseEntity> entry in entries)
		{
			if ((int)((EntityEntry)entry).State == 3)
			{
				entry.Entity.UpdatedAt = DateTime.UtcNow;
			}
		}
		return await _003C_003En__0(cancellationToken);
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private Task<int> _003C_003En__0(CancellationToken cancellationToken = default(CancellationToken))
	{
		return ((DbContext)this).SaveChangesAsync(cancellationToken);
	}
}
