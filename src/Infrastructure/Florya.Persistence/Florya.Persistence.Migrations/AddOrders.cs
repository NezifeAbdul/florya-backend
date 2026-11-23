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
[Migration("20261121194742_AddOrders")]
public class AddOrders : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("Orders", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			OperationBuilder<AddColumnOperation> appUserId = table.Column<string>("nvarchar(450)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 100;
			OperationBuilder<AddColumnOperation> firstName = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 100;
			OperationBuilder<AddColumnOperation> lastName = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 256;
			OperationBuilder<AddColumnOperation> email = table.Column<string>("nvarchar(256)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 50;
			OperationBuilder<AddColumnOperation> phone = table.Column<string>("nvarchar(50)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 300;
			OperationBuilder<AddColumnOperation> address = table.Column<string>("nvarchar(300)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 100;
			OperationBuilder<AddColumnOperation> city = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 100;
			OperationBuilder<AddColumnOperation> country = table.Column<string>("nvarchar(100)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 20;
			OperationBuilder<AddColumnOperation> postalCode = table.Column<string>("nvarchar(20)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> totalPrice = table.Column<decimal>("decimal(18,2)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 30;
			return new
			{
				Id = id,
				AppUserId = appUserId,
				FirstName = firstName,
				LastName = lastName,
				Email = email,
				Phone = phone,
				Address = address,
				City = city,
				Country = country,
				PostalCode = postalCode,
				TotalPrice = totalPrice,
				Status = table.Column<string>("nvarchar(30)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_Orders", x => (object)x.Id);
			table.ForeignKey("FK_Orders_AspNetUsers_AppUserId", x => (object)x.AppUserId, "AspNetUsers", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)1);
		}, (string)null);
		migrationBuilder.CreateTable("OrderItems", (ColumnsBuilder table) =>
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null).Annotation("SqlServer:Identity", (object)"1, 1");
			OperationBuilder<AddColumnOperation> orderId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> productId = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			int? num = 300;
			OperationBuilder<AddColumnOperation> productTitle = table.Column<string>("nvarchar(300)", (bool?)null, num, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> unitPrice = table.Column<decimal>("decimal(18,2)", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			OperationBuilder<AddColumnOperation> quantity = table.Column<int>("int", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 50;
			OperationBuilder<AddColumnOperation> selectedSize = table.Column<string>("nvarchar(50)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null);
			num = 50;
			return new
			{
				Id = id,
				OrderId = orderId,
				ProductId = productId,
				ProductTitle = productTitle,
				UnitPrice = unitPrice,
				Quantity = quantity,
				SelectedSize = selectedSize,
				SelectedColor = table.Column<string>("nvarchar(50)", (bool?)null, num, false, (string)null, true, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				CreatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null),
				UpdatedAt = table.Column<DateTime>("datetime2", (bool?)null, (int?)null, false, (string)null, false, (object)null, (string)null, (string)null, (bool?)null, (string)null, (string)null, (int?)null, (int?)null, (bool?)null)
			};
		}, (string)null, table =>
		{
			table.PrimaryKey("PK_OrderItems", x => (object)x.Id);
			table.ForeignKey("FK_OrderItems_Orders_OrderId", x => (object)x.OrderId, "Orders", "Id", (string)null, (ReferentialAction)0, (ReferentialAction)2);
		}, (string)null);
		migrationBuilder.CreateIndex("IX_OrderItems_OrderId", "OrderItems", "OrderId", (string)null, false, (string)null, (bool[])null);
		migrationBuilder.CreateIndex("IX_Orders_AppUserId", "Orders", "AppUserId", (string)null, false, (string)null, (bool[])null);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("OrderItems", (string)null);
		migrationBuilder.DropTable("Orders", (string)null);
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", (object)"10.0.9").HasAnnotation("Relational:MaxIdentifierLength", (object)128);
		SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder, 1L, 1);
		modelBuilder.Entity("Florya.Domain.Entities.AppUser", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Id"), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("AccessFailedCount"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Address").HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AvatarUrl"), "nvarchar(max)");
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
		modelBuilder.Entity("Florya.Domain.Entities.Order", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Address").IsRequired(true).HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AppUserId").IsRequired(true), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("City").IsRequired(true).HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Country").IsRequired(true).HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Email").IsRequired(true).HasMaxLength(256), "nvarchar(256)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("FirstName").IsRequired(true).HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("LastName").IsRequired(true).HasMaxLength(100), "nvarchar(100)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Phone").HasMaxLength(50), "nvarchar(50)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("PostalCode").HasMaxLength(20), "nvarchar(20)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Status").IsRequired(true).HasMaxLength(30), "nvarchar(30)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(b.Property<decimal>("TotalPrice"), "decimal(18,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "AppUserId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "Orders");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.OrderItem", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("OrderId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("ProductId"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ProductTitle").IsRequired(true).HasMaxLength(300), "nvarchar(300)");
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Quantity"), "int");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SelectedColor").HasMaxLength(50), "nvarchar(50)");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("SelectedSize").HasMaxLength(50), "nvarchar(50)");
			RelationalPropertyBuilderExtensions.HasColumnType<decimal>(b.Property<decimal>("UnitPrice"), "decimal(18,2)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "OrderId" });
			RelationalEntityTypeBuilderExtensions.ToTable(b, "OrderItems");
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
		modelBuilder.Entity("Florya.Domain.Entities.RefreshToken", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			RelationalPropertyBuilderExtensions.HasColumnType<int>(b.Property<int>("Id").ValueGeneratedOnAdd(), "int");
			SqlServerPropertyBuilderExtensions.UseIdentityColumn<int>(b.Property<int>("Id"), 1L, 1);
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("AppUserId").IsRequired(true), "nvarchar(450)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("CreatedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("ExpiresAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("ReplacedByToken"), "nvarchar(max)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime?>(b.Property<DateTime?>("RevokedAt"), "datetime2");
			RelationalPropertyBuilderExtensions.HasColumnType<string>(b.Property<string>("Token").IsRequired(true).HasMaxLength(500), "nvarchar(500)");
			RelationalPropertyBuilderExtensions.HasColumnType<DateTime>(b.Property<DateTime>("UpdatedAt"), "datetime2");
			b.HasKey(new string[1] { "Id" });
			b.HasIndex(new string[1] { "AppUserId" });
			b.HasIndex(new string[1] { "Token" }).IsUnique(true);
			RelationalEntityTypeBuilderExtensions.ToTable(b, "RefreshTokens");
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
		modelBuilder.Entity("Florya.Domain.Entities.Order", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", (string)null).WithMany((string)null).HasForeignKey(new string[1] { "AppUserId" })
				.OnDelete((DeleteBehavior)1)
				.IsRequired(true);
		}));
		modelBuilder.Entity("Florya.Domain.Entities.OrderItem", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.Order", "Order").WithMany("Items").HasForeignKey(new string[1] { "OrderId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("Order");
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
		modelBuilder.Entity("Florya.Domain.Entities.RefreshToken", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.HasOne("Florya.Domain.Entities.AppUser", "AppUser").WithMany((string)null).HasForeignKey(new string[1] { "AppUserId" })
				.OnDelete((DeleteBehavior)3)
				.IsRequired(true);
			b.Navigation("AppUser");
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
		modelBuilder.Entity("Florya.Domain.Entities.Order", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Items");
		}));
		modelBuilder.Entity("Florya.Domain.Entities.Product", (Action<EntityTypeBuilder>)((EntityTypeBuilder b) =>
		{
			b.Navigation("Images");
			b.Navigation("Reviews");
		}));
	}
}
