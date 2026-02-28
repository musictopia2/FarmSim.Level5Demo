namespace FamSimDataAccessLibrary.Upgrades;
public class InventoryStorageUpgradePlanDatabase() : ListDataAccess<InventoryStorageUpgradePlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    IInventoryStorageUpgradePlanProvider,
    IDocumentImporter<InventoryStorageUpgradePlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "InventoryStorageUpgradePlan";

    Task IDocumentImporter<InventoryStorageUpgradePlanDocument>.ImportAsync(BasicList<InventoryStorageUpgradePlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    public async Task<InventoryStorageUpgradePlanDocument> GetUpgradesAsync(string profileId)
    {
        BasicList<InventoryStorageUpgradePlanDocument> list = await GetDocumentsAsync();
        return list.Single(x => x.ProfileId == profileId && x.IsAutomated == false); //has to start out manually.
        //return list.GetSingleDocument(farm);
    }

    async Task<InventoryStorageUpgradePlanModel> IInventoryStorageUpgradePlanProvider.GetPlanAsync(FarmKey farm, bool automated)
    {
        if (farm.IsBaseline == false)
        {
            return new();
        }
        BasicList<InventoryStorageUpgradePlanDocument> list = await GetDocumentsAsync();
        var document = list.Single(x => x.ProfileId == farm.ProfileId && x.IsAutomated == automated);
        InventoryStorageUpgradePlanModel output = new()
        {
            BarnUpgrades = document.BarnUpgrades,
            SiloUpgrades = document.SiloUpgrades,
        };
        return output;
    }
}