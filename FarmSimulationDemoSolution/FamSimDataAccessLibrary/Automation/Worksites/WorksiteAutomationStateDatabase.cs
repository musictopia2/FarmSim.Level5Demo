namespace FamSimDataAccessLibrary.Automation.Worksites;
public class WorksiteAutomationStateDatabase(FarmKey farm) : ListDataAccess <WorksiteAutomationStateDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorksiteAutomationProfile
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorksiteAutomationState";
    async Task<BasicList<WorksiteAutomationStateModel>> IWorksiteAutomationProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Worksites;
    }
    async Task IWorksiteAutomationProfile.SaveAsync(BasicList<WorksiteAutomationStateModel> worksites)
    {
        var list = await GetDocumentsAsync();
        if (list.HasAnyDocument(farm) == false)
        {
            WorksiteAutomationStateDocument newItem = new()
            {
                Worksites = worksites,
                Farm = farm
            };
            list.Add(newItem);
        }
        else
        {
            list.GetSingleDocument(farm).Worksites = worksites;
        }
        await UpsertRecordsAsync(list);
    }
}