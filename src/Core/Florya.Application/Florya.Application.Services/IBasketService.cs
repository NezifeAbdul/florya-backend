using System.Threading.Tasks;
using Florya.Application.DTOs.BasketDtos;

namespace Florya.Application.Services;

public interface IBasketService
{
	Task<BasketDto> GetBasketAsync(string userId);

	Task<BasketDto> AddItemAsync(string userId, AddBasketItemDto dto);

	Task<BasketDto> UpdateItemAsync(string userId, int itemId, UpdateBasketItemDto dto);

	Task<BasketDto> RemoveItemAsync(string userId, int itemId);

	Task ClearBasketAsync(string userId);
}
