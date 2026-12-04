using System.Net;
using AutoMapper;
using foodies_api.Interfaces.Repositories;
using foodies_api.Interfaces.Services;
using foodies_api.Models;
using foodies_api.Models.Dtos.Requests;
using foodies_api.Models.Entities;

namespace foodies_api.Services;

    /// <summary>
    /// Provides services for managing users, including retrieving, updating, and deleting user data.
    /// </summary>
    public class ReviewsService : IReviewsService
    {
        private readonly ILogger<ReviewsService> _logger;
        private readonly IMapper _mapper;
        private readonly IReviewsRepository _repository;        

       public ReviewsService(ILogger<ReviewsService> logger, IMapper mapper, IReviewsRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }

        /// <summary>
        /// Retrieves a list of all reviews by user id.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResult{T}"/> containing a list of users if successful, 
        /// </returns>
        public async Task<ApiResult<List<Review>>> GetReviewsByUserId(Guid userId)
        {
            var result = await _repository.GetReviewsByUserId(userId);

            if(!result.Success)
            {
                _logger.LogError($"Failed to get review");
                return new ApiResult<List<Review>> 
                { 
                    IsSuccess = false, 
                    StatusCode = HttpStatusCode.BadRequest, 
                    Errors = result.Errors,
                };
            }

            _logger.LogInformation("Successfully got reviews");
            return new ApiResult<List<Review>> { Data = result.Data, IsSuccess = true, StatusCode = HttpStatusCode.OK };
        }

        /// <summary>
        /// Updates a user's review.
        /// </summary>
        /// <param name="request">The <see cref="ReviewUpdateRequest"/> containing the updated user information.</param>
        /// <returns>
        /// An <see cref="ApiResult{T}"/> containing the updated user if successful
        /// </returns>
        // public async Task<ApiResult<User>> UpdateUser(Guid userId, UserUpdateRequest request)
        // {
        //     var result = await _repository.UpdateReview(userId, request);

        //     if (!result.Success)
        //     {
        //         _logger.LogError($"Failed to update user with ID {userId}");
        //         return new ApiResult<User>
        //         {
        //             IsSuccess = false,
        //             StatusCode = HttpStatusCode.BadRequest,
        //             Errors = [$"Unable to update user with user ID {userId}"]
        //         };
        //     }

        //     _logger.LogInformation($"Successfully updated user with ID {userId}");
        //     return new ApiResult<User> { Data = result.Data, IsSuccess = true, StatusCode = HttpStatusCode.OK };
        // }
    }
