using System;
using System.Linq.Expressions;
using Florya.Application.DTOs;
using FluentValidation;

namespace Florya.Application.Validations.FaqValidations;

public class CreateFaqCategoryValidator : AbstractValidator<CreateFaqCategoryDto>
{
	public CreateFaqCategoryValidator()
	{
		DefaultValidatorExtensions.MaximumLength<CreateFaqCategoryDto>((IRuleBuilder<CreateFaqCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateFaqCategoryDto, string>((IRuleBuilder<CreateFaqCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateFaqCategoryDto, string>>)((CreateFaqCategoryDto x) => x.TitleAz))), 200);
		DefaultValidatorExtensions.MaximumLength<CreateFaqCategoryDto>((IRuleBuilder<CreateFaqCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateFaqCategoryDto, string>((IRuleBuilder<CreateFaqCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateFaqCategoryDto, string>>)((CreateFaqCategoryDto x) => x.TitleEn))), 200);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<CreateFaqCategoryDto, int>((IRuleBuilder<CreateFaqCategoryDto, int>)(object)base.RuleFor<int>((Expression<Func<CreateFaqCategoryDto, int>>)((CreateFaqCategoryDto x) => x.DisplayOrder)), 0);
	}
}
