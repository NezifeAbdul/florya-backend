using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.UserDtos;
using FluentValidation;

namespace Florya.Application.Validations.UserValidations;

public class RefreshTokenValidator : AbstractValidator<RefreshTokenRequestDto>
{
	public RefreshTokenValidator()
	{
		DefaultValidatorOptions.WithMessage<RefreshTokenRequestDto, string>(DefaultValidatorExtensions.NotEmpty<RefreshTokenRequestDto, string>((IRuleBuilder<RefreshTokenRequestDto, string>)(object)base.RuleFor<string>((Expression<Func<RefreshTokenRequestDto, string>>)((RefreshTokenRequestDto x) => x.RefreshToken))), "Refresh token tələb olunur.");
	}
}
