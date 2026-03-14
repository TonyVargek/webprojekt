namespace WebProjekt.Models;

public class ProgressModel
{
    public ProgressModel()
    {
        if (LevelOfKnowledge == null)
            LevelOfKnowledge = "A0";
    }
    public Guid Id { get; set; }
    public int HowManyTasksDone { get; set; }
    public string LevelOfKnowledge { get; set; } = "A0";
    public int DailyStreak { get; set; }
    public int MaxDailyStreak { get; set; }
    public Guid UserId { get; set; }
    public required UserModel User { get; set; }

}