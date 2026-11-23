using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
	public void Configure(EntityTypeBuilder<Order> builder)
	{
		builder.HasKey((Expression<Func<Order, object>>)((Order o) => o.Id));
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.FirstName)).IsRequired(true).HasMaxLength(100);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.LastName)).IsRequired(true).HasMaxLength(100);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.Email)).IsRequired(true).HasMaxLength(256);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.Phone)).HasMaxLength(50);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.Address)).IsRequired(true).HasMaxLength(300);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.City)).IsRequired(true).HasMaxLength(100);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.Country)).IsRequired(true).HasMaxLength(100);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.PostalCode)).HasMaxLength(20);
		builder.Property<string>((Expression<Func<Order, string>>)((Order o) => o.Status)).IsRequired(true).HasMaxLength(30);
		RelationalPropertyBuilderExtensions.HasColumnType<decimal>(builder.Property<decimal>((Expression<Func<Order, decimal>>)((Order o) => o.TotalPrice)), "decimal(18,2)");
		builder.HasOne<AppUser>((Expression<Func<Order, AppUser>>)null).WithMany((string)null).HasForeignKey((Expression<Func<Order, object>>)((Order o) => o.AppUserId))
			.OnDelete((DeleteBehavior)1);
		builder.HasMany<OrderItem>((Expression<Func<Order, IEnumerable<OrderItem>>>)((Order o) => o.Items)).WithOne((Expression<Func<OrderItem, Order>>)((OrderItem i) => i.Order)).HasForeignKey((Expression<Func<OrderItem, object>>)((OrderItem i) => i.OrderId))
			.OnDelete((DeleteBehavior)3);
	}
}
