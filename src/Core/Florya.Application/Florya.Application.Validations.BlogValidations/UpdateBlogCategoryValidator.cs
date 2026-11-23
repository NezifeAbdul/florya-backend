using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.BlogCategoryDtos;
using FluentValidation;

namespace Florya.Application.Validations.BlogValidations;

public class UpdateBlogCategoryValidator : AbstractValidator<UpdateBlogCategoryDto>
{
	public UpdateBlogCategoryValidator()
	{
		DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateBlogCategoryDto>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.NotEmpty<UpdateBlogCategoryDto, string>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateBlogCategoryDto, string>>)((UpdateBlogCategoryDto x) => x.TitleAz))), "Azərbaycanca başlıq tələb olunur."), 100), "Başlıq 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateBlogCategoryDto>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.NotEmpty<UpdateBlogCategoryDto, string>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateBlogCategoryDto, string>>)((UpdateBlogCategoryDto x) => x.TitleEn))), "İngiliscə başlıq tələb olunur."), 100), "Başlıq 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.Matches<UpdateBlogCategoryDto>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateBlogCategoryDto>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)DefaultValidatorOptions.WithMessage<UpdateBlogCategoryDto, string>(DefaultValidatorExtensions.NotEmpty<UpdateBlogCategoryDto, string>((IRuleBuilder<UpdateBlogCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateBlogCategoryDto, string>>)((UpdateBlogCategoryDto x) => x.Slug))), "Slug tələb olunur."), 120), "Slug 120 simvoldan çox ola bilməz."), "^[a-z0-9]+(?:-[a-z0-9]+)*$"), "Slug yalnız kiçik hərf, rəqəm və tire içərə bilər.");
	}
}
