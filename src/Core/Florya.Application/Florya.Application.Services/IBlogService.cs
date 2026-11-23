using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.BlogCategoryDtos;
using Florya.Application.DTOs.BlogDtos;

namespace Florya.Application.Services;

public interface IBlogService
{
	Task<IEnumerable<BlogListDto>> GetAllBlogsAsync(bool onlyPublished = false);

	Task<BlogDto?> GetBlogByIdAsync(int id);

	Task<BlogDto?> GetBlogBySlugAsync(string slug);

	Task<IEnumerable<BlogListDto>> GetBlogsByCategoryAsync(int categoryId);

	Task<BlogDto> CreateBlogAsync(CreateBlogDto dto);

	Task<BlogDto> UpdateBlogAsync(int id, UpdateBlogDto dto);

	Task DeleteBlogAsync(int id);

	Task PublishBlogAsync(int id);

	Task UnpublishBlogAsync(int id);

	Task<IEnumerable<BlogCategoryDto>> GetAllCategoriesAsync();

	Task<BlogCategoryDto?> GetCategoryByIdAsync(int id);

	Task<BlogCategoryDto> CreateCategoryAsync(CreateBlogCategoryDto dto);

	Task<BlogCategoryDto> UpdateCategoryAsync(int id, UpdateBlogCategoryDto dto);

	Task DeleteCategoryAsync(int id);
}
