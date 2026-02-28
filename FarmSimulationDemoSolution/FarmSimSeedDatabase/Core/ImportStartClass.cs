namespace FarmSimSeedDatabase.Core;
public static class ImportStartClass
{
    public static async Task ImportStartAsync()
    {
        IDocumentImporter<FarmKey> db = new StartFarmDatabase();
        await db.ImportAsync(FarmHelperClass.GetAllCompleteFarms()); //clearly needs all so you have all farms.
    }
}