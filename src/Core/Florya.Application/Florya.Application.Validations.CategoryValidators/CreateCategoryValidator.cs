using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.CategoryDtos;
using FluentValidation;

namespace Florya.Application.Validations.CategoryValidators;

public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
{
	public CreateCategoryValidator()
	{
		DefaultValidatorExtensions.MaximumLength<CreateCategoryDto>((IRuleBuilder<CreateCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateCategoryDto, string>((IRuleBuilder<CreateCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateCategoryDto, string>>)((CreateCategoryDto x) => x.TitleAz))), 100);
		DefaultValidatorExtensions.MaximumLength<CreateCategoryDto>((IRuleBuilder<CreateCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateCategoryDto, string>((IRuleBuilder<CreateCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateCategoryDto, string>>)((CreateCategoryDto x) => x.TitleEn))), 100);
		DefaultValidatorOptions.WithMessage<CreateCategoryDto, string>(DefaultValidatorExtensions.Matches<CreateCategoryDto>((IRuleBuilder<CreateCategoryDto, string>)(object)DefaultValidatorExtensions.MaximumLength<CreateCategoryDto>((IRuleBuilder<CreateCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateCategoryDto, string>((IRuleBuilder<CreateCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateCategoryDto, string>>)((CreateCategoryDto x) => x.Slug))), 120), "^[a-z0-9]+(?:-[a-z0-9]+)*$"), "Slug yalnız kiçik hərf, rəqəm və tire içərə bilər.");
	}
}
