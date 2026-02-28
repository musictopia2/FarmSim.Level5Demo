namespace FamSimDataAccessLibrary.Automation.Gifts;
public class GiftProfileDatabase() : ListDataAccess <GiftProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IGiftProfile
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "GiftProfile";
    async Task<GiftProfileModel> IGiftProfile.LoadAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        if (list.Exists(x => x.Farm == farm) == false)
        {
            return new();
        }
        var item = list.GetSingleDocument(farm);
        return item.Profile;
    }
    async Task IGiftProfile.SaveAsync(FarmKey farm, GiftProfileModel profile)
    {
        var list = await GetDocumentsAsync();
        if (list.Exists(x => x.Farm == farm) == false)
        {
            var document = new GiftProfileDocument
            {
                Farm = farm,
                Profile = profile
            };
            list.Add(document);
        }
        else
        {
            var item = list.GetSingleDocument(farm);
            item.Profile = profile;
        }
        await UpsertRecordsAsync(list);
    }
}