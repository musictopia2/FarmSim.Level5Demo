namespace FarmSimServicesLibrary.Factories;
public class AchievementFactory : IAchievementFactory
{
    AchievementServicesContext IAchievementFactory.GetAchievementServices(FarmKey farm)
    {
        return new()
        {
            AchievementPlanProvider = new AchievementPlanDatabase(),
            AchievementProfile = new AchievementProfileDatabase(farm)
        };
    }
}