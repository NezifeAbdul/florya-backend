using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.CategoryDtos;

namespace Florya.Application.Services;

public interface ICategoryService
{
	Task<IEnumerable<CategoryDto>> GetAllAsync();

	Task<CategoryDto?> GetByIdAsync(int id);

	Task<CategoryDto> CreateAsync(CreateCategoryDto dto);

	Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto);

	Task DeleteAsync(int id);
}
