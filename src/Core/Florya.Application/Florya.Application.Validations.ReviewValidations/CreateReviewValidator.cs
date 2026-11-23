using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.ReviewDtos;
using FluentValidation;

namespace Florya.Application.Validations.ReviewValidations;

public class CreateReviewValidator : AbstractValidator<CreateReviewDto>
{
	public CreateReviewValidator()
	{
		DefaultValidatorOptions.WithMessage<CreateReviewDto, int>(DefaultValidatorExtensions.GreaterThan<CreateReviewDto, int>((IRuleBuilder<CreateReviewDto, int>)(object)base.RuleFor<int>((Expression<Func<CreateReviewDto, int>>)((CreateReviewDto x) => x.ProductId)), 0), "Məhsul seçilməlidir.");
		DefaultValidatorOptions.WithMessage<CreateReviewDto, int>(DefaultValidatorExtensions.InclusiveBetween<CreateReviewDto, int>((IRuleBuilder<CreateReviewDto, int>)(object)base.RuleFor<int>((Expression<Func<CreateReviewDto, int>>)((CreateReviewDto x) => x.Rating)), 1, 5), "Reytinq 1 ilə 5 arasında olmalıdır.");
		DefaultValidatorOptions.WithMessage<CreateReviewDto, string>(DefaultValidatorExtensions.MaximumLength<CreateReviewDto>((IRuleBuilder<CreateReviewDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateReviewDto, string>(DefaultValidatorExtensions.NotEmpty<CreateReviewDto, string>((IRuleBuilder<CreateReviewDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateReviewDto, string>>)((CreateReviewDto x) => x.Comment))), "Şərh boş ola bilməz."), 1000), "Şərh 1000 simvoldan çox ola bilməz.");
	}
}
