namespace FamSimDataAccessLibrary.Balance;
public class BalanceProfileDatabase() : ListDataAccess<BalanceProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IBaseBalanceProvider,
    IDocumentImporter<BalanceProfileDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "BalanceCraftingTimes";
    async Task<BaseBalanceProfile> IBaseBalanceProvider.GetBaseBalanceAsync(string profileId, EnumTimeBalanceMode mode)
    {
        var list = await GetDocumentsAsync();
        var firsts = list.Single(x => x.Mode == mode && x.ProfileId == profileId);
        BaseBalanceProfile output = new()
        {
            AnimalTimeMultiplier = firsts.AnimalTimeMultiplier,
            CropTimeMultiplier = firsts.CropTimeMultiplier,
            TreeTimeMultiplier = firsts.TreeTimeMultiplier,
            WorkshopTimeMultiplier = firsts.WorkshopTimeMultiplier,
            WorksiteTimeMultiplier = firsts.WorksiteTimeMultiplier
        };
        return output;
    }
    Task IDocumentImporter<BalanceProfileDocument>.ImportAsync(BasicList<BalanceProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}