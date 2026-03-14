namespace WebProjekt.Models;

public class FriendModel
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public required UserModel User { get; set; }

    public Guid UserFriendId { get; set; }
    public required UserModel UserFriend { get; set; }

    public DateTime WhenBecameFriends { get; set; }
}