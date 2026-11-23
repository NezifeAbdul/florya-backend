using System;
using Florya.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace Florya.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260621091150_Unit-1")]
public class Unit1 : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("AspNetRoles", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 256;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 256;
			return new
			{
				Id = id,
				Name = name,
				NormalizedName = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ConcurrencyStamp = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetRoles", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("AspNetUsers", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 100;
			OperationBuilder<AddColumnOperation> firstName = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 100;
			OperationBuilder<AddColumnOperation> lastName = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> role = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> isActive = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> createdAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, "GETUTCDATE()", (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 300;
			OperationBuilder<AddColumnOperation> address = table.Column<string>("nvarchar(300)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 100;
			OperationBuilder<AddColumnOperation> city = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 100;
			OperationBuilder<AddColumnOperation> country = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 20;
			OperationBuilder<AddColumnOperation> postalCode = table.Column<string>("nvarchar(20)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 256;
			OperationBuilder<AddColumnOperation> userName = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 256;
			OperationBuilder<AddColumnOperation> normalizedUserName = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 256;
			OperationBuilder<AddColumnOperation> email = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 256;
			return new
			{
				Id = id,
				FirstName = firstName,
				LastName = lastName,
				Role = role,
				IsActive = isActive,
				CreatedAt = createdAt,
				Address = address,
				City = city,
				Country = country,
				PostalCode = postalCode,
				UserName = userName,
				NormalizedUserName = normalizedUserName,
				Email = email,
				NormalizedEmail = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				EmailConfirmed = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				PasswordHash = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				SecurityStamp = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ConcurrencyStamp = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				PhoneNumber = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				PhoneNumberConfirmed = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				TwoFactorEnabled = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				LockoutEnd = table.Column<DateTimeOffset>("datetimeoffset", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				LockoutEnabled = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				AccessFailedCount = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetUsers", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("BlogCategories", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 200;
			OperationBuilder<AddColumnOperation> titleAz = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 200;
			OperationBuilder<AddColumnOperation> titleEn = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 250;
			return new
			{
				Id = id,
				TitleAz = titleAz,
				TitleEn = titleEn,
				Slug = table.Column<string>("nvarchar(250)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_BlogCategories", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("Categories", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 200;
			OperationBuilder<AddColumnOperation> titleAz = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 200;
			OperationBuilder<AddColumnOperation> titleEn = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 250;
			return new
			{
				Id = id,
				TitleAz = titleAz,
				TitleEn = titleEn,
				Slug = table.Column<string>("nvarchar(250)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Categories", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("Collections", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 200;
			OperationBuilder<AddColumnOperation> titleAz = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 200;
			OperationBuilder<AddColumnOperation> titleEn = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 500;
			return new
			{
				Id = id,
				TitleAz = titleAz,
				TitleEn = titleEn,
				Image = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Collections", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("FaqCategories", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 200;
			OperationBuilder<AddColumnOperation> titleAz = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 200;
			return new
			{
				Id = id,
				TitleAz = titleAz,
				TitleEn = table.Column<string>("nvarchar(200)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				DisplayOrder = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_FaqCategories", x => (object)x.Id);
		}, (string)null);
		migrationBuilder.CreateTable("AspNetRoleClaims", (ColumnsBuilder table) => new
		{
			Id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1"),
			RoleId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			ClaimType = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			ClaimValue = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetRoleClaims", x => (object)x.Id);
			table.ForeignKey("FK_AspNetRoleClaims_AspNetRoles_RoleId", x => (object)x.RoleId, "AspNetRoles", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("AspNetUserClaims", (ColumnsBuilder table) => new
		{
			Id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1"),
			UserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			ClaimType = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			ClaimValue = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetUserClaims", x => (object)x.Id);
			table.ForeignKey("FK_AspNetUserClaims_AspNetUsers_UserId", x => (object)x.UserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("AspNetUserLogins", (ColumnsBuilder table) => new
		{
			LoginProvider = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			ProviderKey = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			ProviderDisplayName = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			UserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetUserLogins", x => (object)new { x.LoginProvider, x.ProviderKey });
			table.ForeignKey("FK_AspNetUserLogins_AspNetUsers_UserId", x => (object)x.UserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("AspNetUserRoles", (ColumnsBuilder table) => new
		{
			UserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			RoleId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetUserRoles", x => (object)new { x.UserId, x.RoleId });
			table.ForeignKey("FK_AspNetUserRoles_AspNetRoles_RoleId", x => (object)x.RoleId, "AspNetRoles", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
			table.ForeignKey("FK_AspNetUserRoles_AspNetUsers_UserId", x => (object)x.UserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("AspNetUserTokens", (ColumnsBuilder table) => new
		{
			UserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			LoginProvider = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			Name = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			Value = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_AspNetUserTokens", x => (object)new { x.UserId, x.LoginProvider, x.Name });
			table.ForeignKey("FK_AspNetUserTokens_AspNetUsers_UserId", x => (object)x.UserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("Baskets", (ColumnsBuilder table) => new
		{
			Id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1"),
			AppUserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
			UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Baskets", x => (object)x.Id);
			table.ForeignKey("FK_Baskets_AspNetUsers_AppUserId", x => (object)x.AppUserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("Blogs", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 300;
			OperationBuilder<AddColumnOperation> titleAz = table.Column<string>("nvarchar(300)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 300;
			OperationBuilder<AddColumnOperation> titleEn = table.Column<string>("nvarchar(300)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 350;
			OperationBuilder<AddColumnOperation> slug = table.Column<string>("nvarchar(350)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> excerptAz = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> excerptEn = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> contentAz = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> contentEn = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 500;
			OperationBuilder<AddColumnOperation> coverImage = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 150;
			OperationBuilder<AddColumnOperation> authorAz = table.Column<string>("nvarchar(150)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 150;
			return new
			{
				Id = id,
				TitleAz = titleAz,
				TitleEn = titleEn,
				Slug = slug,
				ExcerptAz = excerptAz,
				ExcerptEn = excerptEn,
				ContentAz = contentAz,
				ContentEn = contentEn,
				CoverImage = coverImage,
				AuthorAz = authorAz,
				AuthorEn = table.Column<string>("nvarchar(150)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsPublished = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				PublishedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				BlogCategoryId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Blogs", x => (object)x.Id);
			table.ForeignKey("FK_Blogs_BlogCategories_BlogCategoryId", x => (object)x.BlogCategoryId, "BlogCategories", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
		}, (string)null);
		migrationBuilder.CreateTable("Products", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 250;
			OperationBuilder<AddColumnOperation> titleAz = table.Column<string>("nvarchar(250)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 250;
			OperationBuilder<AddColumnOperation> titleEn = table.Column<string>("nvarchar(250)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 300;
			OperationBuilder<AddColumnOperation> slug = table.Column<string>("nvarchar(300)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> price = table.Column<decimal>("decimal(18,2)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> discountPrice = table.Column<decimal>("decimal(18,2)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 500;
			OperationBuilder<AddColumnOperation> sizes = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 500;
			return new
			{
				Id = id,
				TitleAz = titleAz,
				TitleEn = titleEn,
				Slug = slug,
				Price = price,
				DiscountPrice = discountPrice,
				Sizes = sizes,
				Colors = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				Stock = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsActive = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsFeatured = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CategoryId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CollectionId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Products", x => (object)x.Id);
			table.ForeignKey("FK_Products_Categories_CategoryId", x => (object)x.CategoryId, "Categories", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_Products_Collections_CollectionId", x => (object)x.CollectionId, "Collections", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)3);
		}, (string)null);
		migrationBuilder.CreateTable("Faqs", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 500;
			OperationBuilder<AddColumnOperation> questionAz = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 500;
			return new
			{
				Id = id,
				QuestionAz = questionAz,
				QuestionEn = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				AnswerAz = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				AnswerEn = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsActive = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				DisplayOrder = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				FaqCategoryId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Faqs", x => (object)x.Id);
			table.ForeignKey("FK_Faqs_FaqCategories_FaqCategoryId", x => (object)x.FaqCategoryId, "FaqCategories", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("BasketItems", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			OperationBuilder<AddColumnOperation> quantity = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> selectedSize = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> selectedColor = table.Column<string>("nvarchar(max)", (bool?)null, (int?)null, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 18;
			int? num2 = 2;
			return new
			{
				Id = id,
				Quantity = quantity,
				SelectedSize = selectedSize,
				SelectedColor = selectedColor,
				UnitPrice = table.Column<decimal>("decimal(18,2)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, num, num2, (bool?)null),
				BasketId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ProductId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_BasketItems", x => (object)x.Id);
			table.ForeignKey("FK_BasketItems_Baskets_BasketId", x => (object)x.BasketId, "Baskets", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
			table.ForeignKey("FK_BasketItems_Products_ProductId", x => (object)x.ProductId, "Products", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
		}, (string)null);
		migrationBuilder.CreateTable("Images", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			int? num = 500;
			return new
			{
				Id = id,
				FileName = table.Column<string>("nvarchar(500)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				DisplayOrder = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsPrimary = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				IsHover = table.Column<bool>("bit", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ProductId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Images", x => (object)x.Id);
			table.ForeignKey("FK_Images_Products_ProductId", x => (object)x.ProductId, "Products", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateTable("Reviews", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			OperationBuilder<AddColumnOperation> rating = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 1000;
			return new
			{
				Id = id,
				Rating = rating,
				Comment = table.Column<string>("nvarchar(1000)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				ProductId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				AppUserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Reviews", x => (object)x.Id);
			table.CheckConstraint("CK_Reviews_Rating", "[Rating] >= 1 AND [Rating] <= 5");
			table.ForeignKey("FK_Reviews_AspNetUsers_AppUserId", x => (object)x.AppUserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
			table.ForeignKey("FK_Reviews_Products_ProductId", x => (object)x.ProductId, "Products", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateIndex("IX_AspNetRoleClaims_RoleId", "AspNetRoleClaims", "RoleId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("RoleNameIndex", "AspNetRoles", "NormalizedName", (string)null, true, "[NormalizedName] IS NOT NULL", (bool[])null);
		migrationBuilder.CreateIndex("IX_AspNetUserClaims_UserId", "AspNetUserClaims", "UserId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_AspNetUserLogins_UserId", "AspNetUserLogins", "UserId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_AspNetUserRoles_RoleId", "AspNetUserRoles", "RoleId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("EmailIndex", "AspNetUsers", "NormalizedEmail", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("UserNameIndex", "AspNetUsers", "NormalizedUserName", (string)null, true, "[NormalizedUserName] IS NOT NULL", (bool[])null);
		migrationBuilder.CreateIndex("IX_BasketItems_BasketId", "BasketItems", "BasketId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_BasketItems_ProductId", "BasketItems", "ProductId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Baskets_AppUserId", "Baskets", "AppUserId", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_BlogCategories_Slug", "BlogCategories", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Blogs_BlogCategoryId", "Blogs", "BlogCategoryId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Blogs_Slug", "Blogs", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Categories_Slug", "Categories", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Faqs_FaqCategoryId", "Faqs", "FaqCategoryId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Images_ProductId", "Images", "ProductId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Products_CategoryId", "Products", "CategoryId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Products_CollectionId", "Products", "CollectionId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Products_Slug", "Products", "Slug", (string)null, true, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Reviews_AppUserId", "Reviews", "AppUserId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Reviews_ProductId_AppUserId", "Reviews", new string[2] { "ProductId", "AppUserId" }, (string)null, true, (string)null, (bool[])null);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("AspNetRoleClaims", (string)null);
		migrationBuilder.DropTable("AspNetUserClaims", (string)null);
		migrationBuilder.DropTable("AspNetUserLogins", (string)null);
		migrationBuilder.DropTable("AspNetUserRoles", (string)null);
		migrationBuilder.DropTable("AspNetUserTokens", (string)null);
		migrationBuilder.DropTable("BasketItems", (string)null);
		migrationBuilder.DropTable("Blogs", (string)null);
		migrationBuilder.DropTable("Faqs", (string)null);
		migrationBuilder.DropTable("Images", (string)null);
		migrationBuilder.DropTable("Reviews", (string)null);
		migrationBuilder.DropTable("AspNetRoles", (string)null);
		migrationBuilder.DropTable("Baskets", (string)null);
		migrationBuilder.DropTable("BlogCategories", (string)null);
		migrationBuilder.DropTable("FaqCategories", (string)null);
		migrationBuilder.DropTable("Products", (string)null);
		migrationBuilder.DropTable("AspNetUsers", (string)null);
		migrationBuilder.DropTable("Categories", (string)null);
		migrationBuilder.DropTable("Collections", (string)null);
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", (object)"10.0.8").HasAnnotation("Relational:MaxIdentifierLength", (object)128);
		SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder, 1L, 1);
		modelBuilder.Entity("Florya.Domain.Entities.AppUser", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Id"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessFailedCount"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Address").HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("City").HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ConcurrencyStamp").IsConcurrencyToken(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Country").HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasDefaultValueSql<DateTime>(RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt").ValueGeneratedOnAdd(), "datetime2"), "GETUTCDATE()");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").HasMaxLength(256), "nvarchar(256)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("EmailConfirmed"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("FirstName").IsRequired(true).HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("LastName").IsRequired(true).HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("LockoutEnabled"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTimeOffset?>(b.Property<DateTimeOffset?>("LockoutEnd"), "datetimeoffset");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("NormalizedEmail").HasMaxLength(256), "nvarchar(256)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("NormalizedUserName").HasMaxLength(256), "nvarchar(256)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PasswordHash"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PhoneNumber"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("PhoneNumberConfirmed"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PostalCode").HasMaxLength(20), "nvarchar(20)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Role"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SecurityStamp"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("TwoFactorEnabled"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserName").HasMaxLength(256), "nvarchar(256)");
			b.HasKey(new string[1] { "Id" });
			RelationalIndexBuilderExtensions.HasDatabaseName(b.HasIndex(new string[1] { "NormalizedEmail" }), "EmailIndex");
			RelationalIndexBuilderExtensions.HasFilter(RelationalIndexBuilderExtensions.HasDatabaseName(b.HasIndex(new string[1] { "NormalizedUserName" }).IsUnique(true), "UserNameIndex"), "[NormalizedUserName] IS NOT NULL");
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetUsers", (string)null);
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Basket", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AppUserId").IsRequired(true), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "AppUserId" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Baskets");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.BasketItem", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("BasketId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ProductId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Quantity"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SelectedColor"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SelectedSize"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(b.Property<decimal>("UnitPrice").HasPrecision(18, 2), "decimal(18,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "BasketId" });
			b.HasIndex(new string[1] { "ProductId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "BasketItems");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Blog", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AuthorAz").IsRequired(true).HasMaxLength(150), "nvarchar(150)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AuthorEn").IsRequired(true).HasMaxLength(150), "nvarchar(150)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("BlogCategoryId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ContentAz").IsRequired(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ContentEn").IsRequired(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("CoverImage").IsRequired(true).HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ExcerptAz").IsRequired(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ExcerptEn").IsRequired(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsPublished"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("PublishedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(350), "nvarchar(350)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleAz").IsRequired(true).HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleEn").IsRequired(true).HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "BlogCategoryId" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Blogs");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.BlogCategory", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(250), "nvarchar(250)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleAz").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleEn").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "BlogCategories");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Category", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(250), "nvarchar(250)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleAz").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleEn").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Categories");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Collection", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Image").HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleAz").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleEn").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Collections");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Faq", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AnswerAz").IsRequired(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AnswerEn").IsRequired(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("DisplayOrder"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("FaqCategoryId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("QuestionAz").IsRequired(true).HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("QuestionEn").IsRequired(true).HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "FaqCategoryId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Faqs");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.FaqCategory", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("DisplayOrder"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleAz").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleEn").IsRequired(true).HasMaxLength(200), "nvarchar(200)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "FaqCategories");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Image", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("DisplayOrder"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("FileName").IsRequired(true).HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsHover"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsPrimary"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ProductId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "ProductId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Images");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Product", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("CategoryId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<int?>(b.Property<int?>("CollectionId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Colors").HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal?>(b.Property<decimal?>("DiscountPrice"), "decimal(18,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsActive"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<bool>(b.Property<bool>("IsFeatured"), "bit");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(b.Property<decimal>("Price"), "decimal(18,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Sizes").HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Slug").IsRequired(true).HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Stock"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleAz").IsRequired(true).HasMaxLength(250), "nvarchar(250)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("TitleEn").IsRequired(true).HasMaxLength(250), "nvarchar(250)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "CategoryId" });
			b.HasIndex(new string[1] { "CollectionId" });
			b.HasIndex(new string[1] { "Slug" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Products");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Review", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AppUserId").IsRequired(true), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Comment").IsRequired(true).HasMaxLength(1000), "nvarchar(1000)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ProductId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Rating"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "AppUserId" });
			b.HasIndex(new string[2] { "ProductId", "AppUserId" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Reviews", (Action<TableBuilder>)((TableBuilder t) =>
			{
				t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] >= 1 AND [Rating] <= 5");
			}));
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRole", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Id"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ConcurrencyStamp").IsConcurrencyToken(true), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name").HasMaxLength(256), "nvarchar(256)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("NormalizedName").HasMaxLength(256), "nvarchar(256)");
			b.HasKey(new string[1] { "Id" });
			RelationalIndexBuilderExtensions.HasFilter(RelationalIndexBuilderExtensions.HasDatabaseName(b.HasIndex(new string[1] { "NormalizedName" }).IsUnique(true), "RoleNameIndex"), "[NormalizedName] IS NOT NULL");
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetRoles", (string)null);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClaimType"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClaimValue"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("RoleId").IsRequired(true), "nvarchar(450)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "RoleId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetRoleClaims", (string)null);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClaimType"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ClaimValue"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserId").IsRequired(true), "nvarchar(450)");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "UserId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetUserClaims", (string)null);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("LoginProvider"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ProviderKey"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ProviderDisplayName"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserId").IsRequired(true), "nvarchar(450)");
			b.HasKey(new string[2] { "LoginProvider", "ProviderKey" });
			b.HasIndex(new string[1] { "UserId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetUserLogins", (string)null);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserId"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("RoleId"), "nvarchar(450)");
			b.HasKey(new string[2] { "UserId", "RoleId" });
			b.HasIndex(new string[1] { "RoleId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetUserRoles", (string)null);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("UserId"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("LoginProvider"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Name"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Value"), "nvarchar(max)");
			b.HasKey(new string[3] { "UserId", "LoginProvider", "Name" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "AspNetUserTokens", (string)null);
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Basket", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", "AppUser").WithMany((string)null).HasForeignKey(new string[1] { "AppUserId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("AppUser");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.BasketItem", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.Basket", "Basket").WithMany("Items").HasForeignKey(new string[1] { "BasketId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.HasOne("Florya.Domain.Entities.Product", "Product").WithMany((string)null).HasForeignKey(new string[1] { "ProductId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.Navigation("Basket");
			b.Navigation("Product");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Blog", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.BlogCategory", "BlogCategory").WithMany("Blogs").HasForeignKey(new string[1] { "BlogCategoryId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.Navigation("BlogCategory");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Faq", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.FaqCategory", "FaqCategory").WithMany("Faqs").HasForeignKey(new string[1] { "FaqCategoryId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("FaqCategory");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Image", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.Product", "Product").WithMany("Images").HasForeignKey(new string[1] { "ProductId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("Product");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Product", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.Category", "Category").WithMany("Products").HasForeignKey(new string[1] { "CategoryId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Florya.Domain.Entities.Collection", "Collection").WithMany("Products").HasForeignKey(new string[1] { "CollectionId" })
				.OnDelete((DeleteBehavior)2);
			b.Navigation("Category");
			b.Navigation("Collection");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Review", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", "AppUser").WithMany((string)null).HasForeignKey(new string[1] { "AppUserId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
			b.HasOne("Florya.Domain.Entities.Product", "Product").WithMany("Reviews").HasForeignKey(new string[1] { "ProductId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("AppUser");
			b.Navigation("Product");
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "RoleId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "UserId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "UserId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "RoleId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.HasOne("Florya.Domain.Entities.AppUser", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "UserId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		}));
		modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "UserId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Basket", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Items");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.BlogCategory", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Blogs");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Category", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Products");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Collection", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Products");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.FaqCategory", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Faqs");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Product", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Images");
			b.Navigation("Reviews");
		}));
	}
}
