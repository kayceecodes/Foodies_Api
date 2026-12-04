
namespace foodies_api.Models.Entities;

public interface IReviewsService
{
    public Task<ApiResult<List<Review>>> GetReviewsByUserId(Guid userId);
}