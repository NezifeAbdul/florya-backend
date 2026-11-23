using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class FaqCategoryConfiguration : IEntityTypeConfiguration<FaqCategory>
{
	public void Configure(EntityTypeBuilder<FaqCategory> builder)
	{
		builder.Property<string>((Expression<Func<FaqCategory, string>>)((FaqCategory x) => x.TitleAz)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<FaqCategory, string>>)((FaqCategory x) => x.TitleEn)).HasMaxLength(200).IsRequired(true);
	}
}
