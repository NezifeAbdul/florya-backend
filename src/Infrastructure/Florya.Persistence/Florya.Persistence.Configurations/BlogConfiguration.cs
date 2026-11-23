using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class BlogConfiguration : IEntityTypeConfiguration<Blog>
{
	public void Configure(EntityTypeBuilder<Blog> builder)
	{
		builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.TitleAz)).HasMaxLength(300).IsRequired(true);
		builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.TitleEn)).HasMaxLength(300).IsRequired(true);
		builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.Slug)).HasMaxLength(350).IsRequired(true);
		builder.HasIndex((Expression<Func<Blog, object>>)((Blog x) => x.Slug)).IsUnique(true);
		builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.CoverImage)).HasMaxLength(500);
		builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.AuthorAz)).HasMaxLength(150);
		builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.AuthorEn)).HasMaxLength(150);
		RelationalPropertyBuilderExtensions.HasColumnType<string>(builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.ContentAz)), "nvarchar(max)");
		RelationalPropertyBuilderExtensions.HasColumnType<string>(builder.Property<string>((Expression<Func<Blog, string>>)((Blog x) => x.ContentEn)), "nvarchar(max)");
		builder.HasOne<BlogCategory>((Expression<Func<Blog, BlogCategory>>)((Blog x) => x.BlogCategory)).WithMany((Expression<Func<BlogCategory, IEnumerable<Blog>>>)((BlogCategory x) => x.Blogs)).HasForeignKey((Expression<Func<Blog, object>>)((Blog x) => x.BlogCategoryId))
			.OnDelete((DeleteBehavior)1);
	}
}
