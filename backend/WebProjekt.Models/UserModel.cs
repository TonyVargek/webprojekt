namespace WebProjekt.Models;

public class UserModel
{
    public Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Country { get; set; }
    public required string PhoneNumber { get; set; }
    public DateTime WhenRegistered { get; set; }
    public required string Salt { get; set; }
    public required string Subscription { get; set; }


    public Guid UserLoginId { get; set; }
    public required UserLoginModel UserLogin { get; set; }

    public ICollection<PostModel> Posts { get; set; } = [];
    public ICollection<CommentModel> Comments { get; set; } = [];
    public ICollection<FriendModel> Friends { get; set; } = [];
}