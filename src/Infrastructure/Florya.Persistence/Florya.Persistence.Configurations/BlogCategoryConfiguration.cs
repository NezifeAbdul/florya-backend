using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class BlogCategoryConfiguration : IEntityTypeConfiguration<BlogCategory>
{
	public void Configure(EntityTypeBuilder<BlogCategory> builder)
	{
		builder.Property<string>((Expression<Func<BlogCategory, string>>)((BlogCategory x) => x.TitleAz)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<BlogCategory, string>>)((BlogCategory x) => x.TitleEn)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<BlogCategory, string>>)((BlogCategory x) => x.Slug)).HasMaxLength(250).IsRequired(true);
		builder.HasIndex((Expression<Func<BlogCategory, object>>)((BlogCategory x) => x.Slug)).IsUnique(true);
	}
}
