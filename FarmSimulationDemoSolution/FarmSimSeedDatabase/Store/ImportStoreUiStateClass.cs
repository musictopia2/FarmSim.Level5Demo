namespace FarmSimSeedDatabase.Store;
public static class ImportStoreUiStateClass
{
    public static async Task ImportUiStoreStateAsync()
    {
        BasicList<FarmKey> farms = FarmHelperClass.GetAllCompleteFarms();
        BasicList<StoreUiStateDocument> list = [];
        foreach (var item in farms)
        {
            StoreUiStateDocument document = new()
            {
                Farm = item,
            };
            list.Add(document);
        }
        IDocumentImporter<StoreUiStateDocument> db = new StoreUiStateDatabase();
        await db.ImportAsync(list);
    }
}