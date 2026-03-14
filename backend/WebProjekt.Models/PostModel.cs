namespace WebProjekt.Models;

public class PostModel
{
    public Guid Id { get; set; }
    public required string PostTitle { get; set; }
    public string? PostDescription { get; set; }
    public DateTime WhenPosted { get; set; }

    public bool IsJob { get; set; }

    public required IList<string> Attachables { get; set; }

    public Guid UserWhoPostedId { get; set; }
    public required UserModel UserWhoPosted { get; set; }
    public ICollection<CommentModel> Comments { get; set; } = [];
}