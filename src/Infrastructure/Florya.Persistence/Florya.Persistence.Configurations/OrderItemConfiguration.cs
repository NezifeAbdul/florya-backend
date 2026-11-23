using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
	public void Configure(EntityTypeBuilder<OrderItem> builder)
	{
		builder.HasKey((Expression<Func<OrderItem, object>>)((OrderItem i) => i.Id));
		builder.Property<string>((Expression<Func<OrderItem, string>>)((OrderItem i) => i.ProductTitle)).IsRequired(true).HasMaxLength(300);
		builder.Property<string>((Expression<Func<OrderItem, string>>)((OrderItem i) => i.SelectedSize)).HasMaxLength(50);
		builder.Property<string>((Expression<Func<OrderItem, string>>)((OrderItem i) => i.SelectedColor)).HasMaxLength(50);
		RelationalPropertyBuilderExtensions.HasColumnType<decimal>(builder.Property<decimal>((Expression<Func<OrderItem, decimal>>)((OrderItem i) => i.UnitPrice)), "decimal(18,2)");
	}
}
