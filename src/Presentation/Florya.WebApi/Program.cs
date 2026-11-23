using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Florya.Application.Services;
using Florya.Application.Shared;
using Florya.Application.Shared.Settings;
using Florya.Application.Validations.BlogValidations;
using Florya.Domain.Entities;
using Florya.Infrastructure.Services;
using Florya.Persistence.Contexts;
using Florya.Persistence.Seed;
using Florya.Persistence.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

public class Program
{
	private static async Task Main(string[] args)
	{
		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
		EntityFrameworkServiceCollectionExtensions.AddDbContext<AppDbContext>(builder.Services, (Action<DbContextOptionsBuilder>)((DbContextOptionsBuilder options) =>
		{
			SqlServerDbContextOptionsExtensions.UseSqlServer(options, builder.Configuration.GetConnectionString("DefaultConnection"), (Action<SqlServerDbContextOptionsBuilder>)null);
		}), ServiceLifetime.Scoped, ServiceLifetime.Scoped);
		IdentityEntityFrameworkBuilderExtensions.AddEntityFrameworkStores<AppDbContext>(builder.Services.AddIdentity<AppUser, IdentityRole>((IdentityOptions options) =>
		{
			options.Password.RequireDigit = true;
			options.Password.RequireLowercase = true;
			options.Password.RequireUppercase = true;
			options.Password.RequireNonAlphanumeric = true;
			options.Password.RequiredLength = 8;
			options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15L);
			options.Lockout.MaxFailedAccessAttempts = 5;
			options.Lockout.AllowedForNewUsers = true;
			options.User.RequireUniqueEmail = true;
		})).AddDefaultTokenProviders();
		IConfigurationSection jwtSection = builder.Configuration.GetSection("JwtSettings");
		builder.Services.Configure<JwtSettings>(jwtSection);
		JwtSettings jwtSettings = jwtSection.Get<JwtSettings>();
		JwtBearerExtensions.AddJwtBearer(builder.Services.AddAuthentication((AuthenticationOptions options) =>
		{
			options.DefaultAuthenticateScheme = "Bearer";
			options.DefaultChallengeScheme = "Bearer";
		}), (Action<JwtBearerOptions>)((JwtBearerOptions options) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			options.TokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				ValidIssuer = jwtSettings.Issuer,
				ValidAudience = jwtSettings.Audience,
				IssuerSigningKey = (SecurityKey)new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
				ClockSkew = TimeSpan.Zero
			};
		}));
		builder.Services.AddAuthorization();
		builder.Services.Configure<AdminSeedSettings>(builder.Configuration.GetSection("AdminSeed"));
		builder.Services.AddScoped<IJwtService, JwtService>();
		builder.Services.AddScoped<IAuthService, AuthService>();
		builder.Services.AddScoped<IUserService, UserService>();
		builder.Services.AddScoped<IBlogService, BlogService>();
		builder.Services.AddScoped<IFileService, FileService>();
		builder.Services.AddScoped<IProductService, ProductService>();
		builder.Services.AddScoped<ICategoryService, CategoryService>();
		builder.Services.AddScoped<ICollectionService, CollectionService>();
		builder.Services.AddScoped<IReviewService, ReviewService>();
		builder.Services.AddScoped<IBasketService, BasketService>();
		builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
		builder.Services.AddControllers();
		ServiceCollectionExtensions.AddValidatorsFromAssembly(builder.Services, typeof(CreateBlogCategoryValidator).Assembly, ServiceLifetime.Scoped, (Func<AssemblyScanResult, bool>)null, false);
		FluentValidationMvcExtensions.AddFluentValidationAutoValidation(builder.Services, (Action<FluentValidationAutoValidationConfiguration>)null);
		FluentValidationMvcExtensions.AddFluentValidationClientsideAdapters(builder.Services, (Action<FluentValidationClientModelValidatorProvider>)null);
		builder.Services.AddEndpointsApiExplorer();
		SwaggerGenServiceCollectionExtensions.AddSwaggerGen(builder.Services, (Action<SwaggerGenOptions>)((SwaggerGenOptions c) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected Obj, but got Unknown
			SwaggerGenOptionsExtensions.SwaggerDoc(c, "v1", new OpenApiInfo
			{
				Title = "Florya API",
				Version = "v1"
			});
			SwaggerGenOptionsExtensions.AddSecurityDefinition(c, "Bearer", (IOpenApiSecurityScheme)new OpenApiSecurityScheme
			{
				Name = "Authorization",
				Type = (SecuritySchemeType)1,
				Scheme = "Bearer",
				BearerFormat = "JWT",
				In = (ParameterLocation)1,
				Description = "JWT token daxil edin"
			});
			SwaggerGenOptionsExtensions.AddSecurityRequirement(c, (Func<OpenApiDocument, OpenApiSecurityRequirement>)((OpenApiDocument document) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected Obj, but got Unknown
				//IL_0020: Expected Obj, but got Unknown
				OpenApiSecurityRequirement val = new OpenApiSecurityRequirement();
				OpenApiSecuritySchemeReference key = new OpenApiSecuritySchemeReference("Bearer", document, (string)null);
				((Dictionary<OpenApiSecuritySchemeReference, List<string>>)val)[key] = new List<string>();
				return val;
			}));
		}));
		builder.Services.AddCors((CorsOptions options) =>
		{
			options.AddDefaultPolicy((CorsPolicyBuilder policy) =>
			{
				policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
			});
		});
		WebApplication app = builder.Build();
		await DbInitializer.SeedAdminAsync(app.Services);
		if (app.Environment.IsDevelopment())
		{
			SwaggerBuilderExtensions.UseSwagger((IApplicationBuilder)app, (Action<SwaggerOptions>)null);
			SwaggerUIBuilderExtensions.UseSwaggerUI((IApplicationBuilder)app, (Action<SwaggerUIOptions>)null);
		}
		app.UseHttpsRedirection();
		app.UseStaticFiles();
		app.UseCors();
		app.UseAuthentication();
		app.UseAuthorization();
		app.MapControllers();
		app.Run();
	}
}
