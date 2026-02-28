namespace FamSimDataAccessLibrary.Automation.Trees;
public class TreeAutomationTreeStateDatabase(FarmKey farm) : ListDataAccess<TreeAutomationTreeStateDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    ITreeAutomationProfile
{
    //private readonly FarmKey _farm;
    
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "TreeAutomationTreeState";
    
    async Task<BasicList<TreeAutomationStateModel>> ITreeAutomationProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Trees;
    }
    async Task ITreeAutomationProfile.SaveAsync(BasicList<TreeAutomationStateModel> trees)
    {
        var list = await GetDocumentsAsync();
        if (list.HasAnyDocument(farm) == false)
        {
            TreeAutomationTreeStateDocument newItem = new()
            {
                Trees = trees,
                Farm = farm
            };
            list.Add(newItem);
        }
        else
        {
            list.GetSingleDocument(farm).Trees = trees;
        }
        await UpsertRecordsAsync(list);
    }
}