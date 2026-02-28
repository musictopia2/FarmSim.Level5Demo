namespace FamSimDataAccessLibrary.Automation.Crops;
public class CropAutomationStateDatabase(FarmKey farm) : ListDataAccess<CropAutomationStateDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ICropAutomationProfile
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "CropAutomationState";
    async Task<BasicList<CropAutomationStateModel>> ICropAutomationProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Crops;
    }
    async Task ICropAutomationProfile.SaveAsync(BasicList<CropAutomationStateModel> crops)
    {
        var list = await GetDocumentsAsync();
        if (list.HasAnyDocument(farm) == false)
        {
            CropAutomationStateDocument newItem = new()
            {
                Crops = crops,
                Farm = farm
            };
            list.Add(newItem);
        }
        else
        {
            list.GetSingleDocument(farm).Crops = crops;
        }
        await UpsertRecordsAsync(list);
    }
}