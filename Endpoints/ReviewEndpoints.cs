using foodies_api.Models;
using foodies_api.Models.Entities;

namespace foodies_api.Endpoints;

public static class ReviewEndpoints
{
    public static void ConfigReviewEndpoints(this WebApplication app)
    {
        // app.MapGet("/api/reviews", async Task<IResult> (Guid userId, IReviewsService service) =>
        // {
        //     var result = await service.GetReviewsByUserId(userId);

        //     if (!result.IsSuccess)
        //     {
        //         return TypedResults.BadRequest(result);
        //     }

        //     return TypedResults.Ok(result);
        // })
        // .WithName("Get Logged in User Reviews")
        // .Accepts<string>("application/json")
        // .Produces<ApiResult<List<Review>>>(StatusCodes.Status200OK)
        // .Produces(StatusCodes.Status400BadRequest);
    }
}