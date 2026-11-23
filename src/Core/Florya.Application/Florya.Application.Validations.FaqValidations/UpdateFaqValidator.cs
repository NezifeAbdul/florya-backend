using System;
using System.Linq.Expressions;
using Florya.Application.DTOs;
using FluentValidation;

namespace Florya.Application.Validations.FaqValidations;

public class UpdateFaqValidator : AbstractValidator<UpdateFaqDto>
{
	public UpdateFaqValidator()
	{
		DefaultValidatorOptions.WithMessage<UpdateFaqDto, int>(DefaultValidatorExtensions.GreaterThan<UpdateFaqDto, int>((IRuleBuilder<UpdateFaqDto, int>)(object)base.RuleFor<int>((Expression<Func<UpdateFaqDto, int>>)((UpdateFaqDto x) => x.FaqCategoryId)), 0), "FAQ kateqoriyası seçilməlidir.");
		DefaultValidatorExtensions.MaximumLength<UpdateFaqDto>((IRuleBuilder<UpdateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateFaqDto, string>((IRuleBuilder<UpdateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateFaqDto, string>>)((UpdateFaqDto x) => x.QuestionAz))), 300);
		DefaultValidatorExtensions.MaximumLength<UpdateFaqDto>((IRuleBuilder<UpdateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateFaqDto, string>((IRuleBuilder<UpdateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateFaqDto, string>>)((UpdateFaqDto x) => x.QuestionEn))), 300);
		DefaultValidatorExtensions.MaximumLength<UpdateFaqDto>((IRuleBuilder<UpdateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateFaqDto, string>((IRuleBuilder<UpdateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateFaqDto, string>>)((UpdateFaqDto x) => x.AnswerAz))), 2000);
		DefaultValidatorExtensions.MaximumLength<UpdateFaqDto>((IRuleBuilder<UpdateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateFaqDto, string>((IRuleBuilder<UpdateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateFaqDto, string>>)((UpdateFaqDto x) => x.AnswerEn))), 2000);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<UpdateFaqDto, int>((IRuleBuilder<UpdateFaqDto, int>)(object)base.RuleFor<int>((Expression<Func<UpdateFaqDto, int>>)((UpdateFaqDto x) => x.DisplayOrder)), 0);
	}
}
