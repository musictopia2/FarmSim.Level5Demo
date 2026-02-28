namespace FamSimDataAccessLibrary.Automation.Upgrades;
public class AdvancedUpgradeAutomationProfileDatabase(FarmKey farm) : ListDataAccess <AdvancedUpgradeAutomationProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAdvancedUpgradeAutomationProfile
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AdvancedUpgradeAutomationProfile";
    async Task<BasicList<AdvancedUpgradeAutomationOwnedModel>> IAdvancedUpgradeAutomationProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        if (list.Any(x => x.Farm == farm) == false)
        {
            return [];
        }
        return list.GetSingleDocument(farm).Owned;
    }
    async Task IAdvancedUpgradeAutomationProfile.SaveAsync(BasicList<AdvancedUpgradeAutomationOwnedModel> owns)
    {
        var list = await GetDocumentsAsync();
        AdvancedUpgradeAutomationProfileDocument item;
        if (list.Any(x => x.Farm == farm) == false)
        {
            item = new()
            {
                Farm = farm
            };
            list.Add(item);
        }
        else
        {
            item = list.GetSingleDocument(farm);
        }
        item.Owned = owns;
        await UpsertRecordsAsync(list);
    }
}