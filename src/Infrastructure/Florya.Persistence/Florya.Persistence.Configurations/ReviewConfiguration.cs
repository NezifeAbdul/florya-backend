using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
	public void Configure(EntityTypeBuilder<Review> builder)
	{
		builder.Property<int>((Expression<Func<Review, int>>)((Review x) => x.Rating)).IsRequired(true);
		RelationalEntityTypeBuilderExtensions.HasCheckConstraint<Review>(builder, "CK_Reviews_Rating", "[Rating] >= 1 AND [Rating] <= 5");
		builder.Property<string>((Expression<Func<Review, string>>)((Review x) => x.Comment)).HasMaxLength(1000).IsRequired(true);
		builder.Property<string>((Expression<Func<Review, string>>)((Review x) => x.AppUserId)).IsRequired(true);
		builder.HasIndex((Expression<Func<Review, object>>)((Review x) => new { x.ProductId, x.AppUserId })).IsUnique(true);
		builder.HasOne<Product>((Expression<Func<Review, Product>>)((Review x) => x.Product)).WithMany((Expression<Func<Product, IEnumerable<Review>>>)((Product x) => x.Reviews)).HasForeignKey((Expression<Func<Review, object>>)((Review x) => x.ProductId))
			.OnDelete((DeleteBehavior)3);
		builder.HasOne<AppUser>((Expression<Func<Review, AppUser>>)((Review x) => x.AppUser)).WithMany((string)null).HasForeignKey((Expression<Func<Review, object>>)((Review x) => x.AppUserId))
			.OnDelete((DeleteBehavior)1);
	}
}
