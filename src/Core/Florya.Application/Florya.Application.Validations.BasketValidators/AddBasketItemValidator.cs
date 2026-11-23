using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.BasketDtos;
using FluentValidation;

namespace Florya.Application.Validations.BasketValidators;

public class AddBasketItemValidator : AbstractValidator<AddBasketItemDto>
{
	public AddBasketItemValidator()
	{
		DefaultValidatorOptions.WithMessage<AddBasketItemDto, int>(DefaultValidatorExtensions.GreaterThan<AddBasketItemDto, int>((IRuleBuilder<AddBasketItemDto, int>)(object)base.RuleFor<int>((Expression<Func<AddBasketItemDto, int>>)((AddBasketItemDto x) => x.ProductId)), 0), "Məhsul seçilməlidir.");
		DefaultValidatorOptions.WithMessage<AddBasketItemDto, int>(DefaultValidatorExtensions.GreaterThan<AddBasketItemDto, int>((IRuleBuilder<AddBasketItemDto, int>)(object)base.RuleFor<int>((Expression<Func<AddBasketItemDto, int>>)((AddBasketItemDto x) => x.Quantity)), 0), "Miqdar 0-dan böyük olmalıdır.");
	}
}
