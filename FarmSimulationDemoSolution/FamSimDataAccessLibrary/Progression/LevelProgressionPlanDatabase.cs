namespace FamSimDataAccessLibrary.Progression;
public class LevelProgressionPlanDatabase() : ListDataAccess<LevelProgressionPlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    ILevelProgressionPlanProvider,
    IDocumentImporter<LevelProgressionPlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "LevelProgressionPlan";
    async Task<LevelProgressionPlanModel> ILevelProgressionPlanProvider.GetPlanAsync(FarmKey farm, bool automated)
    {
        if (farm.IsCoin || farm.IsCooperative)
        {
            return new(); //coop and coins don't have level plans.
        }
        BasicList<LevelProgressionPlanDocument> list = await GetDocumentsAsync();
        var document = list.Single(x => x.ProfileId == farm.ProfileId && x.IsAutomated == automated);
        LevelProgressionPlanModel output = new()
        {
            IsEndless = document.IsEndless,
            Tiers = document.Tiers
        };
        return output;
    }
    Task IDocumentImporter<LevelProgressionPlanDocument>.ImportAsync(BasicList<LevelProgressionPlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}