using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Florya.Application.DTOs.ProductLDtos;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Florya.Application.Validations.ProductValidations;

public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
	private static readonly string[] AllowedImageTypes = new string[3] { "image/jpeg", "image/png", "image/webp" };

	public UpdateProductValidator()
	{
		DefaultValidatorExtensions.MaximumLength<UpdateProductDto>((IRuleBuilder<UpdateProductDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateProductDto, string>((IRuleBuilder<UpdateProductDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProductDto, string>>)((UpdateProductDto x) => x.TitleAz))), 200);
		DefaultValidatorExtensions.MaximumLength<UpdateProductDto>((IRuleBuilder<UpdateProductDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateProductDto, string>((IRuleBuilder<UpdateProductDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProductDto, string>>)((UpdateProductDto x) => x.TitleEn))), 200);
		DefaultValidatorOptions.WithMessage<UpdateProductDto, string>(DefaultValidatorExtensions.Matches<UpdateProductDto>((IRuleBuilder<UpdateProductDto, string>)(object)DefaultValidatorExtensions.MaximumLength<UpdateProductDto>((IRuleBuilder<UpdateProductDto, string>)(object)DefaultValidatorExtensions.NotEmpty<UpdateProductDto, string>((IRuleBuilder<UpdateProductDto, string>)(object)base.RuleFor<string>((Expression<Func<UpdateProductDto, string>>)((UpdateProductDto x) => x.Slug))), 250), "^[a-z0-9]+(?:-[a-z0-9]+)*$"), "Slug yalnız kiçik hərf, rəqəm və tire içərə bilər.");
		DefaultValidatorOptions.WithMessage<UpdateProductDto, decimal>(DefaultValidatorExtensions.GreaterThan<UpdateProductDto, decimal>((IRuleBuilder<UpdateProductDto, decimal>)(object)base.RuleFor<decimal>((Expression<Func<UpdateProductDto, decimal>>)((UpdateProductDto x) => x.Price)), 0m), "Qiymət 0-dan böyük olmalıdır.");
		DefaultValidatorOptions.When<UpdateProductDto, decimal?>(DefaultValidatorOptions.WithMessage<UpdateProductDto, decimal?>(DefaultValidatorExtensions.LessThan<UpdateProductDto, decimal>((IRuleBuilder<UpdateProductDto, decimal?>)(object)base.RuleFor<decimal?>((Expression<Func<UpdateProductDto, decimal?>>)((UpdateProductDto x) => x.DiscountPrice)), (Expression<Func<UpdateProductDto, decimal>>)((UpdateProductDto x) => x.Price)), "Endirim qiyməti əsas qiymətdən az olmalıdır."), (Func<UpdateProductDto, bool>)((UpdateProductDto x) => x.DiscountPrice.HasValue), (ApplyConditionTo)0);
		DefaultValidatorExtensions.GreaterThanOrEqualTo<UpdateProductDto, int>((IRuleBuilder<UpdateProductDto, int>)(object)base.RuleFor<int>((Expression<Func<UpdateProductDto, int>>)((UpdateProductDto x) => x.Stock)), 0);
		DefaultValidatorOptions.WithMessage<UpdateProductDto, int>(DefaultValidatorExtensions.GreaterThan<UpdateProductDto, int>((IRuleBuilder<UpdateProductDto, int>)(object)base.RuleFor<int>((Expression<Func<UpdateProductDto, int>>)((UpdateProductDto x) => x.CategoryId)), 0), "Kateqoriya seçilməlidir.");
		DefaultValidatorOptions.When<UpdateProductDto, IFormFile>(DefaultValidatorOptions.WithMessage<UpdateProductDto, IFormFile>(DefaultValidatorExtensions.Must<UpdateProductDto, IFormFile>((IRuleBuilder<UpdateProductDto, IFormFile>)(object)DefaultValidatorOptions.WithMessage<UpdateProductDto, IFormFile>(DefaultValidatorExtensions.Must<UpdateProductDto, IFormFile>((IRuleBuilder<UpdateProductDto, IFormFile>)(object)base.RuleForEach<IFormFile>((Expression<Func<UpdateProductDto, IEnumerable<IFormFile>>>)((UpdateProductDto x) => x.NewImages)), (Func<IFormFile, bool>)((IFormFile file) => file.Length <= 5242880)), "Hər şəkil 5MB-dan böyük ola bilməz."), (Func<IFormFile, bool>)((IFormFile file) => AllowedImageTypes.Contains(file.ContentType))), "Yalnız JPEG, PNG, WebP formatları qəbul edilir."), (Func<UpdateProductDto, bool>)((UpdateProductDto x) => x.NewImages != null), (ApplyConditionTo)0);
	}
}
