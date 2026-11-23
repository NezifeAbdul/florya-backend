using System;
using System.Linq.Expressions;
using Florya.Application.DTOs;
using FluentValidation;

namespace Florya.Application.Validations.FaqValidations;

public class UpdateFaqCategoryValidator : AbstractValidator<UpdateFaqCategoryDto>
{
	public UpdateFaqCategoryValidator()
	{
		DefaultValidatorExtensions.MaximumLength<UpdateFaqCategoryDto>((IRuleBuilder<UpdateFaqCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateFaqCategoryDto, string>((IRuleBuilder<UpdateFaqCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateFaqCategoryDto, string>>)((UpdateFaqCategoryDto x) => x.TitleAz))), 200);
		DefaultValidatorExtensions.MaximumLength<UpdateFaqCategoryDto>((IRuleBuilder<UpdateFaqCategoryDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateFaqCategoryDto, string>((IRuleBuilder<UpdateFaqCategoryDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateFaqCategoryDto, string>>)((UpdateFaqCategoryDto x) => x.TitleEn))), 200);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<UpdateFaqCategoryDto, int>((IRuleBuilder<UpdateFaqCategoryDto, int>)(object)base.RuleFor<int>((Expression<Func<UpdateFaqCategoryDto, int>>)((UpdateFaqCategoryDto x) => x.DisplayOrder)), 0);
	}
}
