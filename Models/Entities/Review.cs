
namespace foodies_api.Models.Entities;

public class Review
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public string Summary { get; set; }
    public string Rating { get; set; }
    public DateTime Created { get; set;}
    public User User { get; set; }
} 
