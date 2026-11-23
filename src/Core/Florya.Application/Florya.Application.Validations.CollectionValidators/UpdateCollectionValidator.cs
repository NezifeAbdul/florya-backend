using System;
using System.Linq.Expressions;
using Florya.Application.DTOs.CollectionDtos;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Florya.Application.Validations.CollectionValidators;

public class UpdateCollectionValidator : AbstractValidator<UpdateCollectionDto>
{
	public UpdateCollectionValidator()
	{
		DefaultValidatorExtensions.MaximumLength<UpdateCollectionDto>((IRuleBuilder<UpdateCollectionDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateCollectionDto, string>((IRuleBuilder<UpdateCollectionDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateCollectionDto, string>>)((UpdateCollectionDto x) => x.TitleAz))), 100);
		DefaultValidatorExtensions.MaximumLength<UpdateCollectionDto>((IRuleBuilder<UpdateCollectionDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateCollectionDto, string>((IRuleBuilder<UpdateCollectionDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateCollectionDto, string>>)((UpdateCollectionDto x) => x.TitleEn))), 100);
		DefaultValidatorOptions.WithMessage<UpdateCollectionDto, IFormFile>(DefaultValidatorExtensions.Must<UpdateCollectionDto, IFormFile>((IRuleBuilder<UpdateCollectionDto, IFormFile>)(object)DefaultValidatorOptions.WithMessage<UpdateCollectionDto, IFormFile>(DefaultValidatorExtensions.Must<UpdateCollectionDto, IFormFile>((IRuleBuilder<UpdateCollectionDto, IFormFile>)(object)base.RuleFor<IFormFile>((Expression<Func<UpdateCollectionDto, IFormFile>>)((UpdateCollectionDto x) => x.Image)), (Func<IFormFile, bool>)((IFormFile file) => file == null || file.Length <= 5242880)), "Şəkil 5MB-dan böyük ola bilməz."), (Func<IFormFile, bool>)((IFormFile file) => file == null || new ReadOnlySpan<string>(new string[3] { "image/jpeg", "image/png", "image/webp" }).Contains(file.ContentType))), "Yalnız JPEG, PNG, WebP formatları qəbul edilir.");
	}
}
