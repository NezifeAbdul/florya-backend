using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		builder.Property<string>((Expression<Func<Product, string>>)((Product x) => x.TitleAz)).HasMaxLength(250).IsRequired(true);
		builder.Property<string>((Expression<Func<Product, string>>)((Product x) => x.TitleEn)).HasMaxLength(250).IsRequired(true);
		builder.Property<string>((Expression<Func<Product, string>>)((Product x) => x.Slug)).HasMaxLength(300).IsRequired(true);
		builder.HasIndex((Expression<Func<Product, object>>)((Product x) => x.Slug)).IsUnique(true);
		RelationalPropertyBuilderExtensions.HasColumnType<decimal>(builder.Property<decimal>((Expression<Func<Product, decimal>>)((Product x) => x.Price)), "decimal(18,2)");
		RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(builder.Property<decimal?>((Expression<Func<Product, decimal?>>)((Product x) => x.DiscountPrice)), "decimal(18,2)");
		builder.Property<string>((Expression<Func<Product, string>>)((Product x) => x.Sizes)).HasMaxLength(500);
		builder.Property<string>((Expression<Func<Product, string>>)((Product x) => x.Colors)).HasMaxLength(500);
		builder.HasOne<Category>((Expression<Func<Product, Category>>)((Product x) => x.Category)).WithMany((Expression<Func<Category, IEnumerable<Product>>>)((Category x) => x.Products)).HasForeignKey((Expression<Func<Product, object>>)((Product x) => x.CategoryId))
			.OnDelete((DeleteBehavior)1);
		builder.HasOne<Collection>((Expression<Func<Product, Collection>>)((Product x) => x.Collection)).WithMany((Expression<Func<Collection, IEnumerable<Product>>>)((Collection x) => x.Products)).HasForeignKey((Expression<Func<Product, object>>)((Product x) => x.CollectionId))
			.OnDelete((DeleteBehavior)2);
	}
}
