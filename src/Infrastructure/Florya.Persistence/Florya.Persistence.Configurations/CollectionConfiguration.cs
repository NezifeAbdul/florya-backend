using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class CollectionConfiguration : IEntityTypeConfiguration<Collection>
{
	public void Configure(EntityTypeBuilder<Collection> builder)
	{
		builder.Property<string>((Expression<Func<Collection, string>>)((Collection x) => x.TitleAz)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<Collection, string>>)((Collection x) => x.TitleEn)).HasMaxLength(200).IsRequired(true);
		builder.Property<string>((Expression<Func<Collection, string>>)((Collection x) => x.Image)).HasMaxLength(500);
	}
}
