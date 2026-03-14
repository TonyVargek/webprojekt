namespace WebProjekt.Models;

public class ChatModel
{
    public Guid Id { get; set; }
    public ICollection<UserModel> UsersInChat { get; set; } = [];
    public ICollection<MessageModel> Messages { get; set; } = [];
}
