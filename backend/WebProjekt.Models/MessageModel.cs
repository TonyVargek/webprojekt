namespace WebProjekt.Models;

public class MessageModel
{
    public Guid Id { get; set; }
    public required string MessageContent { get; set; }
    public DateTime WhenSent { get; set; }
    public Guid WhereSentId { get; set; }
    public required ChatModel WhereSent { get; set; }
    public Guid WhoSentId { get; set; }
    public required UserModel WhoSent { get; set; }
}