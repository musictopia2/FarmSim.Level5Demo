namespace FamSimDataAccessLibrary.Achievements;
public class AchievementPlanDocument
{
    public string Theme { get; set; } = "";
    public string ProfileId { get; set; } = "";
    public bool IsAutomated { get; set; }
    public BasicList<AchievementPlanModel> AchievementPlans { get; set; } = []; //this is everything needed for the achievements.
}