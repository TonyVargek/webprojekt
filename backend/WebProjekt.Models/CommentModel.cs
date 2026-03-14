namespace WebProjekt.Models;

public class CommentModel
{
    public Guid Id { get; set; }
    public required string CommentContent { get; set; }
    public DateTime WhenPosted { get; set; }

    public Guid PostId { get; set; }
    public required PostModel Post { get; set; }

    public Guid UserWhoPostedId { get; set; }
    public required UserModel UserWhoPosted { get; set; }
}