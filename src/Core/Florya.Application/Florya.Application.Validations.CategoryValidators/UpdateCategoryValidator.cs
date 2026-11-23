using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.CategoryDtos;
using FluentValidation;

namespace Florya.Application.Validations.CategoryValidators;

public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
{
	public UpdateCategoryValidator()
	{
		DefaultValidatorExtensions.MaximumLength<UpdateCategoryDto>((IRuleBuilder<UpdateCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateCategoryDto, string>((IRuleBuilder<UpdateCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateCategoryDto, string>>)((UpdateCategoryDto x) => x.TitleAz))), 100);
		DefaultValidatorExtensions.MaximumLength<UpdateCategoryDto>((IRuleBuilder<UpdateCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateCategoryDto, string>((IRuleBuilder<UpdateCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateCategoryDto, string>>)((UpdateCategoryDto x) => x.TitleEn))), 100);
		DefaultValidatorOptions.WithMessage<UpdateCategoryDto, string>(DefaultValidatorExtensions.Matches<UpdateCategoryDto>((IRuleBuilder<UpdateCategoryDto, string>)(object)DefaultValidatorExtensions.MaximumLength<UpdateCategoryDto>((IRuleBuilder<UpdateCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateCategoryDto, string>((IRuleBuilder<UpdateCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateCategoryDto, string>>)((UpdateCategoryDto x) => x.Slug))), 120), "^[a-z0-9]+(?:-[a-z0-9]+)*$"), "Slug yalnız kiçik hərf, rəqəm və tire içərə bilər.");
	}
}
