using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.UserDtos;
using FluentValidation;
using FluentValidation.Validators;

namespace Florya.Application.Validations.UserValidations;

public class LoginValidator : AbstractValidator<LoginDto>
{
	public LoginValidator()
	{
		DefaultValidatorOptions.WithMessage<LoginDto, string>(DefaultValidatorExtensions.EmailAddress<LoginDto>((IRuleBuilder<LoginDto, string>)(object)DefaultValidatorOptions.WithMessage<LoginDto, string>(DefaultValidatorExtensions.NotEmpty<LoginDto, string>((IRuleBuilder<LoginDto, string>)(object)base.RuleFor<string>((Expression<Func<LoginDto, string>>)((LoginDto x) => x.Email))), "Email boş ola bilməz."), (EmailValidationMode)1), "Düzgün email formatı daxil edin.");
		DefaultValidatorOptions.WithMessage<LoginDto, string>(DefaultValidatorExtensions.NotEmpty<LoginDto, string>((IRuleBuilder<LoginDto, string>)(object)base.RuleFor<string>((Expression<Func<LoginDto, string>>)((LoginDto x) => x.Password))), "Şifrə boş ola bilməz.");
	}
}
