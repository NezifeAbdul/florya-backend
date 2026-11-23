using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.CollectionDtos;

namespace Florya.Application.Services;

public interface ICollectionService
{
	Task<IEnumerable<CollectionDto>> GetAllAsync();

	Task<CollectionDto?> GetByIdAsync(int id);

	Task<CollectionDto> CreateAsync(CreateCollectionDto dto);

	Task<CollectionDto> UpdateAsync(int id, UpdateCollectionDto dto);

	Task DeleteAsync(int id);
}
