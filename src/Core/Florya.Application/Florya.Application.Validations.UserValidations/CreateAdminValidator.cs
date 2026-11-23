using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.UserDtos;
using FluentValidation;
using FluentValidation.Validators;

namespace Florya.Application.Validations.UserValidations;

public class CreateAdminValidator : AbstractValidator<CreateAdminDto>
{
	public CreateAdminValidator()
	{
		DefaultValidatorExtensions.MaximumLength<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.NotEmpty<CreateAdminDto, string>((IRuleBuilder<CreateAdminDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateAdminDto, string>>)((CreateAdminDto x) => x.FirstName))), "Ad tələb olunur."), 100);
		DefaultValidatorExtensions.MaximumLength<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.NotEmpty<CreateAdminDto, string>((IRuleBuilder<CreateAdminDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateAdminDto, string>>)((CreateAdminDto x) => x.LastName))), "Soyad tələb olunur."), 100);
		DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.EmailAddress<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.NotEmpty<CreateAdminDto, string>((IRuleBuilder<CreateAdminDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateAdminDto, string>>)((CreateAdminDto x) => x.Email))), "Email tələb olunur."), (EmailValidationMode)1), "Email formatı düzgün deyil.");
		DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.Matches<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.Matches<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.Matches<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.Matches<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.MinimumLength<CreateAdminDto>((IRuleBuilder<CreateAdminDto, string>)(object)DefaultValidatorOptions.WithMessage<CreateAdminDto, string>(DefaultValidatorExtensions.NotEmpty<CreateAdminDto, string>((IRuleBuilder<CreateAdminDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateAdminDto, string>>)((CreateAdminDto x) => x.Password))), "Şifrə tələb olunur."), 8), "Şifrə ən azı 8 simvol olmalıdır."), "[A-Z]"), "Şifrədə ən azı 1 böyük hərf olmalıdır."), "[a-z]"), "Şifrədə ən azı 1 kiçik hərf olmalıdır."), "[0-9]"), "Şifrədə ən azı 1 rəqəm olmalıdır."), "[^a-zA-Z0-9]"), "Şifrədə ən azı 1 xüsusi simvol olmalıdır.");
	}
}
