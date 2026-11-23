using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.UserDtos;
using FluentValidation;

namespace Florya.Application.Validations.UserValidations;

public class UpdateProfileValidator : AbstractValidator<UpdateProfileDto>
{
	public UpdateProfileValidator()
	{
		DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateProfileDto>((IRuleBuilder<UpdateProfileDto, string>)(object)DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorExtensions.NotEmpty<UpdateProfileDto, string>((IRuleBuilder<UpdateProfileDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProfileDto, string>>)((UpdateProfileDto x) => x.FirstName))), "Ad boş ola bilməz."), 100), "Ad 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateProfileDto>((IRuleBuilder<UpdateProfileDto, string>)(object)DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorExtensions.NotEmpty<UpdateProfileDto, string>((IRuleBuilder<UpdateProfileDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProfileDto, string>>)((UpdateProfileDto x) => x.LastName))), "Soyad boş ola bilməz."), 100), "Soyad 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorOptions.When<UpdateProfileDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateProfileDto>((IRuleBuilder<UpdateProfileDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProfileDto, string>>)((UpdateProfileDto x) => x.Address)), 300), (Func<UpdateProfileDto, bool>)((UpdateProfileDto x) => x.Address != null), (ApplyConditionTo)0), "Ünvan 300 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorOptions.When<UpdateProfileDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateProfileDto>((IRuleBuilder<UpdateProfileDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProfileDto, string>>)((UpdateProfileDto x) => x.City)), 100), (Func<UpdateProfileDto, bool>)((UpdateProfileDto x) => x.City != null), (ApplyConditionTo)0), "Şəhər 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorOptions.When<UpdateProfileDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateProfileDto>((IRuleBuilder<UpdateProfileDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProfileDto, string>>)((UpdateProfileDto x) => x.Country)), 100), (Func<UpdateProfileDto, bool>)((UpdateProfileDto x) => x.Country != null), (ApplyConditionTo)0), "Ölkə 100 simvoldan çox ola bilməz.");
		DefaultValidatorOptions.WithMessage<UpdateProfileDto, string>(DefaultValidatorOptions.When<UpdateProfileDto, string>(DefaultValidatorExtensions.MaximumLength<UpdateProfileDto>((IRuleBuilder<UpdateProfileDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProfileDto, string>>)((UpdateProfileDto x) => x.PostalCode)), 20), (Func<UpdateProfileDto, bool>)((UpdateProfileDto x) => x.PostalCode != null), (ApplyConditionTo)0), "Poçt kodu 20 simvoldan çox ola bilməz.");
	}
}
