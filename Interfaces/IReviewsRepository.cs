using foodies_api.Models.Dtos.Responses;
using foodies_api.Models.Entities;

namespace foodies_api.Interfaces.Repositories
{
    public interface IReviewsRepository
    {
        public Task<RepositoryResponse<List<Review>>> GetReviewsByUserId(Guid userId);
        public Task<RepositoryResponse<Review>> GetReviewById(int id);
        public Task<RepositoryResponse<Review>> UpdateReview(int id);
        public Task<RepositoryResponse<Review>> DeleteReviewById(int id);
        public Task<RepositoryResponse<Review>> DeleteReviewsByUserId(Guid userId);
    }
}