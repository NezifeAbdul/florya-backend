using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Application.DTOs.UserDtos;
using FluentValidation;

namespace Florya.Application.Validations.UserValidations;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
{
	public ChangePasswordValidator()
	{
		DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.NotEmpty<ChangePasswordDto, string>((IRuleBuilder<ChangePasswordDto, string>)(object)base.RuleFor<string>((Expression<Func<ChangePasswordDto, string>>)((ChangePasswordDto x) => x.CurrentPassword))), "Mövcud şifrə boş ola bilməz.");
		DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.NotEqual<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.Matches<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.Matches<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.Matches<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.Matches<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.MinimumLength<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.NotEmpty<ChangePasswordDto, string>((IRuleBuilder<ChangePasswordDto, string>)(object)base.RuleFor<string>((Expression<Func<ChangePasswordDto, string>>)((ChangePasswordDto x) => x.NewPassword))), "Yeni şifrə boş ola bilməz."), 8), "Şifrə ən az 8 simvol olmalıdır."), "[A-Z]"), "Şifrədə ən az 1 böyük hərf olmalıdır."), "[a-z]"), "Şifrədə ən az 1 kiçik hərf olmalıdır."), "[0-9]"), "Şifrədə ən az 1 rəqəm olmalıdır."), "[\\W_]"), "Şifrədə ən az 1 xüsusi simvol olmalıdır."), (Expression<Func<ChangePasswordDto, string>>)((ChangePasswordDto x) => x.CurrentPassword), (IEqualityComparer<string>)null), "Yeni şifrə köhnə şifrə ilə eyni ola bilməz.");
		DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.Equal<ChangePasswordDto>((IRuleBuilder<ChangePasswordDto, string>)(object)DefaultValidatorOptions.WithMessage<ChangePasswordDto, string>(DefaultValidatorExtensions.NotEmpty<ChangePasswordDto, string>((IRuleBuilder<ChangePasswordDto, string>)(object)base.RuleFor<string>((Expression<Func<ChangePasswordDto, string>>)((ChangePasswordDto x) => x.ConfirmNewPassword))), "Şifrənin təkrarı boş ola bilməz."), (Expression<Func<ChangePasswordDto, string>>)((ChangePasswordDto x) => x.NewPassword), (IEqualityComparer<string>)null), "Şifrələr uyğun gəlmir.");
	}
}
