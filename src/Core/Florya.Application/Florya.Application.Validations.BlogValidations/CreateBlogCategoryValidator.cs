using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.BlogCategoryDtos;
using FluentValidation;

namespace Florya.Application.Validations.BlogValidations;

public class CreateBlogCategoryValidator : AbstractValidator<CreateBlogCategoryDto>
{
	public CreateBlogCategoryValidator()
	{
		DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.MaximumLength<CreateBlogCategoryDto>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.NotEmpty<CreateBlogCategoryDto, string>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateBlogCategoryDto, string>>)((CreateBlogCategoryDto x) => x.TitleAz))), "Azərbaycanca başlıq tələb olunur."), 100), "Başlıq 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.MaximumLength<CreateBlogCategoryDto>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.NotEmpty<CreateBlogCategoryDto, string>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateBlogCategoryDto, string>>)((CreateBlogCategoryDto x) => x.TitleEn))), "İngiliscə başlıq tələb olunur."), 100), "Başlıq 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.Matches<CreateBlogCategoryDto>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.MaximumLength<CreateBlogCategoryDto>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateBlogCategoryDto, string>(DefaultValidatorExtensions.NotEmpty<CreateBlogCategoryDto, string>((IRuleBuilder<CreateBlogCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateBlogCategoryDto, string>>)((CreateBlogCategoryDto x) => x.Slug))), "Slug tələb olunur."), 120), "Slug 120 simvoldan çox ola bilməz."), "^[a-z0-9]+(?:-[a-z0-9]+)*$"), "Slug yalnız kiçik hərf, rəqəm və tire içərə bilər.");
	}
}
