using foodies_api.Data;
using foodies_api.Interfaces.Repositories;
using foodies_api.Models.Dtos.Requests;
using foodies_api.Models.Dtos.Responses;
using foodies_api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace foodies_api.Repositories;

    /// <summary>
    /// Provides repository methods for managing user entities in the database.
    /// </summary>
    public class ReviewsRepository//: IReviewsRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ReviewsRepository> _logger;

        public ReviewsRepository(AppDbContext context, ILogger<ReviewsRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a list of all users from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="RepositoryResponse{T}"/> containing a list of users if successful
        /// </returns>
        public async Task<RepositoryResponse<List<Review>>> GetReviewsByUserId(int id)
        {
            try
            {
                var reviews = await _context.Reviews.ToListAsync();

                return new RepositoryResponse<List<Review>>()
                {
                    Success = true,
                    Data = reviews
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get users");
                return new RepositoryResponse<List<Review>>()
                {
                    Success = false,
                    Errors = [ex.Message]
                };
            }
        }

        /// <summary>
        /// Get Review By Id
        /// </summary>
        /// <returns>
        /// A <see cref="RepositoryResponse{T}"/> containing a review retrieved by id
        /// </returns>
        public async Task<RepositoryResponse<Review>> GetReviewsById(int id)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);

                return new RepositoryResponse<Review>()
                {
                    Success = true,
                    Data = review
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get users");
                return new RepositoryResponse<Review>()
                {
                    Success = false,
                    Errors = [ex.Message]
                };
            }
        }

        /// <summary>
        /// Updates a review
        /// </summary>
        public async Task<RepositoryResponse> UpdateReview(int reviewId, Guid userId, ReviewUpdateRequest request)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);

                if (user == null)
                {
                    _logger.LogWarning($"User with ID, {userId}, was not found");
                    return new RepositoryResponse()
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }
                
                var review = await _context.Reviews.FindAsync(reviewId);

                if (review == null)
                {
                    _logger.LogWarning($"Review with ID, {reviewId}, was not found");
                    return new RepositoryResponse()
                    {
                        Success = false,
                        Message = "Review not found"
                    };
                }

                _context.Entry(review).CurrentValues.SetValues(request);
                await _context.SaveChangesAsync();

                return new RepositoryResponse()
                {
                    Success = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to update user with ID {userId}");
                return new RepositoryResponse()
                {
                    Success = false,
                    Errors = [ex.Message]
                };
            }
        }
    }
