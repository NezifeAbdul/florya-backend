using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.CollectionDtos;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Florya.Application.Validations.CollectionValidators;

public class CreateCollectionValidator : AbstractValidator<CreateCollectionDto>
{
	public CreateCollectionValidator()
	{
		DefaultValidatorExtensions.MaximumLength<CreateCollectionDto>((IRuleBuilder<CreateCollectionDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateCollectionDto, string>((IRuleBuilder<CreateCollectionDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateCollectionDto, string>>)((CreateCollectionDto x) => x.TitleAz))), 100);
		DefaultValidatorExtensions.MaximumLength<CreateCollectionDto>((IRuleBuilder<CreateCollectionDto, string>)(object)DefaultValidatorExtensions.NotEmpty<CreateCollectionDto, string>((IRuleBuilder<CreateCollectionDto, string>)(object)base.RuleFor<string>((Expression<Func<CreateCollectionDto, string>>)((CreateCollectionDto x) => x.TitleEn))), 100);
		DefaultValidatorOptions.WithMessage<CreateCollectionDto, IFormFile>(DefaultValidatorExtensions.Must<CreateCollectionDto, IFormFile>((IRuleBuilder<CreateCollectionDto, IFormFile>)(object)DefaultValidatorOptions.WithMessage<CreateCollectionDto, IFormFile>(DefaultValidatorExtensions.Must<CreateCollectionDto, IFormFile>((IRuleBuilder<CreateCollectionDto, IFormFile>)(object)base.RuleFor<IFormFile>((Expression<Func<CreateCollectionDto, IFormFile>>)((CreateCollectionDto x) => x.Image)), (Func<IFormFile, bool>)((IFormFile file) => file == null || file.Length <= 5242880)), "Şəkil 5MB-dan böyük ola bilməz."), (Func<IFormFile, bool>)((IFormFile file) => file == null || new ReadOnlySpan<string>(new string[3] { "image/jpeg", "image/png", "image/webp" }).Contains(file.ContentType))), "Yalnız JPEG, PNG, WebP formatları qəbul edilir.");
	}
}
