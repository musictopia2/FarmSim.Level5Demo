namespace FamSimDataAccessLibrary.Automation.Gifts;
public class GiftPlanDatabase() : ListDataAccess <GiftPlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IGiftPlanProvider,
    IDocumentImporter<GiftPlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "GiftPlan";
    async Task<GiftPlanModel> IGiftPlanProvider.GetPlanAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        var document = list.Single(x => x.ProfileId == farm.ProfileId);
        return document.Plan;
    }
    Task IDocumentImporter<GiftPlanDocument>.ImportAsync(BasicList<GiftPlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}