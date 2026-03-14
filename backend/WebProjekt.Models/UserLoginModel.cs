namespace WebProjekt.Models;

public class UserLoginModel
{
    public Guid Id { get; set; }
    public required string EmailAddress { get; set; }
    public required string Password { get; set; }
}