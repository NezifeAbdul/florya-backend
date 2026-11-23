using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.BasketDtos;
using FluentValidation;

namespace Florya.Application.Validations.BasketValidators;

public class UpdateBasketItemValidator : AbstractValidator<UpdateBasketItemDto>
{
	public UpdateBasketItemValidator()
	{
		DefaultValidatorOptions.WithMessage<UpdateBasketItemDto, int>(DefaultValidatorExtensions.GreaterThan<UpdateBasketItemDto, int>((IRuleBuilder<UpdateBasketItemDto, int>)(object)base.RuleFor<int>((Expression<Func<UpdateBasketItemDto, int>>)((UpdateBasketItemDto x) => x.Quantity)), 0), "Miqdar 0-dan böyük olmalıdır.");
	}
}
