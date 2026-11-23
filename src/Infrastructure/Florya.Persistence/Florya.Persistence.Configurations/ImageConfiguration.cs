using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class ImageConfiguration : IEntityTypeConfiguration<Image>
{
	public void Configure(EntityTypeBuilder<Image> builder)
	{
		builder.Property<string>((Expression<Func<Image, string>>)((Image x) => x.FileName)).HasMaxLength(500).IsRequired(true);
		builder.Property<int>((Expression<Func<Image, int>>)((Image x) => x.DisplayOrder)).IsRequired(true);
		builder.Property<bool>((Expression<Func<Image, bool>>)((Image x) => x.IsPrimary)).IsRequired(true);
		builder.Property<bool>((Expression<Func<Image, bool>>)((Image x) => x.IsHover)).IsRequired(true);
		builder.HasOne<Product>((Expression<Func<Image, Product>>)((Image x) => x.Product)).WithMany((Expression<Func<Product, IEnumerable<Image>>>)((Product x) => x.Images)).HasForeignKey((Expression<Func<Image, object>>)((Image x) => x.ProductId))
			.OnDelete((DeleteBehavior)3);
	}
}
