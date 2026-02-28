namespace FamSimDataAccessLibrary.Automation.Workshops;
public class WorkshopAutomationBuildingLaneStateDatabase(FarmKey farm) : ListDataAccess<WorkshopAutomationBuildingLaneStateDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    IWorkshopAutomationProfile
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkshopAutomationBuildingLaneState";

    async Task<BasicList<WorkshopAutomationBuildingLaneStateModel>> IWorkshopAutomationProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Workshops;
    }

    async Task IWorkshopAutomationProfile.SaveAsync(BasicList<WorkshopAutomationBuildingLaneStateModel> items)
    {
        var list = await GetDocumentsAsync();
        if (list.HasAnyDocument(farm) == false)
        {
            WorkshopAutomationBuildingLaneStateDocument newItem = new()
            {
                Workshops = items,
                Farm = farm
            };
            list.Add(newItem);
        }
        else
        {
            list.GetSingleDocument(farm).Workshops = items;
        }
        await UpsertRecordsAsync(list);
    }
}