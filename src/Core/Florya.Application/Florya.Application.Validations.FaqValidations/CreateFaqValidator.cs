using System;
using System.Linq.Expressions;
using Florya.Application.DTOs;
using FluentValidation;

namespace Florya.Application.Validations.FaqValidations;

public class CreateFaqValidator : AbstractValidator<CreateFaqDto>
{
	public CreateFaqValidator()
	{
		DefaultValidatorOptions.WithMessage<CreateFaqDto, int>(DefaultValidatorExtensions.GreaterThan<CreateFaqDto, int>((IRuleBuilder<CreateFaqDto, int>)(object)base.RuleFor<int>((Expression<Func<CreateFaqDto, int>>)((CreateFaqDto x) => x.FaqCategoryId)), 0), "FAQ kateqoriyası seçilməlidir.");
		DefaultValidatorExtensions.MaximumLength<CreateFaqDto>((IRuleBuilder<CreateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateFaqDto, string>((IRuleBuilder<CreateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateFaqDto, string>>)((CreateFaqDto x) => x.QuestionAz))), 300);
		DefaultValidatorExtensions.MaximumLength<CreateFaqDto>((IRuleBuilder<CreateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateFaqDto, string>((IRuleBuilder<CreateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateFaqDto, string>>)((CreateFaqDto x) => x.QuestionEn))), 300);
		DefaultValidatorExtensions.MaximumLength<CreateFaqDto>((IRuleBuilder<CreateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateFaqDto, string>((IRuleBuilder<CreateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateFaqDto, string>>)((CreateFaqDto x) => x.AnswerAz))), 2000);
		DefaultValidatorExtensions.MaximumLength<CreateFaqDto>((IRuleBuilder<CreateFaqDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateFaqDto, string>((IRuleBuilder<CreateFaqDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateFaqDto, string>>)((CreateFaqDto x) => x.AnswerEn))), 2000);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<CreateFaqDto, int>((IRuleBuilder<CreateFaqDto, int>)(object)base.RuleFor<int>((Expression<Func<CreateFaqDto, int>>)((CreateFaqDto x) => x.DisplayOrder)), 0);
	}
}
