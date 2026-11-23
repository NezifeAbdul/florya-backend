using System;
using System.Linq.Expressions;
using Florya.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Florya.Persistence.Configurations;

public class FaqConfiguration : IEntityTypeConfiguration<Faq>
{
	public void Configure(EntityTypeBuilder<Faq> builder)
	{
		builder.HasKey((Expression<Func<Faq, object>>)((Faq x) => x.Id));
		builder.Property<string>((Expression<Func<Faq, string>>)((Faq x) => x.QuestionAz)).IsRequired(true).HasMaxLength(500);
		builder.Property<string>((Expression<Func<Faq, string>>)((Faq x) => x.QuestionEn)).IsRequired(true).HasMaxLength(500);
		builder.Property<string>((Expression<Func<Faq, string>>)((Faq x) => x.AnswerAz)).IsRequired(true);
		builder.Property<string>((Expression<Func<Faq, string>>)((Faq x) => x.AnswerEn)).IsRequired(true);
	}
}
