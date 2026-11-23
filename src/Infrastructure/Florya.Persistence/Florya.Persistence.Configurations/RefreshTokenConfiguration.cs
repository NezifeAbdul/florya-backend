using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
	public void Configure(EntityTypeBuilder<RefreshToken> builder)
	{
		builder.Property<string>((Expression<Func<RefreshToken, string>>)((RefreshToken x) => x.Token)).HasMaxLength(500).IsRequired(true);
		builder.HasIndex((Expression<Func<RefreshToken, object>>)((RefreshToken x) => x.Token)).IsUnique(true);
		builder.Property<string>((Expression<Func<RefreshToken, string>>)((RefreshToken x) => x.AppUserId)).IsRequired(true);
		builder.HasOne<AppUser>((Expression<Func<RefreshToken, AppUser>>)((RefreshToken x) => x.AppUser)).WithMany((string)null).HasForeignKey((Expression<Func<RefreshToken, object>>)((RefreshToken x) => x.AppUserId))
			.OnDelete((DeleteBehavior)3);
	}
}
