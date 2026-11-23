using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Florya.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
	public void Configure(EntityTypeBuilder<AppUser> builder)
	{
		builder.Property<string>((Expression<Func<AppUser, string>>)((AppUser x) => x.FirstName)).HasMaxLength(100).IsRequired(true);
		builder.Property<string>((Expression<Func<AppUser, string>>)((AppUser x) => x.LastName)).HasMaxLength(100).IsRequired(true);
		builder.Property<string>((Expression<Func<AppUser, string>>)((AppUser x) => x.Address)).HasMaxLength(300);
		builder.Property<string>((Expression<Func<AppUser, string>>)((AppUser x) => x.City)).HasMaxLength(100);
		builder.Property<string>((Expression<Func<AppUser, string>>)((AppUser x) => x.Country)).HasMaxLength(100);
		builder.Property<string>((Expression<Func<AppUser, string>>)((AppUser x) => x.PostalCode)).HasMaxLength(20);
		builder.Property<UserRole>((Expression<Func<AppUser, UserRole>>)((AppUser x) => x.Role)).HasConversion<int>();
		RelationalPropertyBuilderExtensions.HasDefaultValueSql<DateTime>(builder.Property<DateTime>((Expression<Func<AppUser, DateTime>>)((AppUser x) => x.CreatedAt)), "GETUTCDATE()");
	}
}
