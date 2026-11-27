using System.Collections.Generic;
using System.Threading.Tasks;
using Florya.Application.DTOs.ReviewDtos;

namespace Florya.Application.Services;

public interface IReviewService
{
	Task<IEnumerable<ReviewDto>> GetByProductIdAsync(int productId);

	Task<IEnumerable<ReviewDto>> GetLatestAsync(int count);

	Task<ReviewDto> CreateAsync(string userId, CreateReviewDto dto);

	Task DeleteAsync(int reviewId, string userId, bool isAdmin = false);
}
