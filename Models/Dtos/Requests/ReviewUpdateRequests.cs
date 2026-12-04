using System.ComponentModel.DataAnnotations;
using foodies_api.Models.Entities;

namespace foodies_api.Models.Dtos.Requests;

public class ReviewUpdateRequest
{
    [Required(ErrorMessage = "User's ID is required")]
    public Guid UserId { get; set; }

    public string Summary { get; set; }
    public string Rating { get; set; }
}
