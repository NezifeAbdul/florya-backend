using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.Common;
using Florya.Application.DTOs.ImagesDtos;
using Florya.Application.DTOs.ProductLDtos;

namespace Florya.Application.Services;

public interface IProductService
{
	Task<PagedResultDto<ProductListDto>> GetAllAsync(ProductFilterDto filter, bool onlyActive = false);

	Task<ProductDto?> GetByIdAsync(int id);

	Task<ProductDto?> GetBySlugAsync(string slug);

	Task<IEnumerable<ProductListDto>> GetFeaturedAsync(int count = 8);

	Task<ProductDto> CreateAsync(CreateProductDto dto);

	Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto);

	Task DeleteAsync(int id);

	Task DeleteImageAsync(int productId, int imageId);

	Task SetPrimaryImageAsync(int productId, int imageId);

	Task SetHoverImageAsync(int productId, int imageId);

	Task ReorderImagesAsync(int productId, ReorderImagesDto dto);
}
