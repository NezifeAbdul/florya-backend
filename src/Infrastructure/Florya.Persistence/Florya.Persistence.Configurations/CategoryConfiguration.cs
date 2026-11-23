using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
	public void Configure(EntityTypeBuilder<Category> builder)
	{
		builder.Property<string>((Expression<Func<Category, string>>)((Category x) => x.TitleAz)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<Category, string>>)((Category x) => x.TitleEn)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<Category, string>>)((Category x) => x.Slug)).HasMaxLength(250).IsRequired(true);
		builder.HasIndex((Expression<Func<Category, object>>)((Category x) => x.Slug)).IsUnique(true);
	}
}
