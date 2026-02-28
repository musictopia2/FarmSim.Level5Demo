namespace FamSimDataAccessLibrary.Achievements;
public class AchievementPlanDatabase() : ListDataAccess<AchievementPlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAchievementPlanProvider,
    IDocumentImporter<AchievementPlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AchievementPlan";
    async Task<BasicList<AchievementPlanModel>> IAchievementPlanProvider.GetPlanAsync(FarmKey farm, bool automated)
    {
        if (farm.IsCooperative || farm.IsCoin)
        {
            return []; //coop can't do achievements.
        }
        var list = await GetDocumentsAsync();
        var item = list.Single(x => x.Theme == farm.Theme && x.IsAutomated == automated);
        return item.AchievementPlans;
    }
    Task IDocumentImporter<AchievementPlanDocument>.ImportAsync(BasicList<AchievementPlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    
}