namespace FarmSimSeedDatabase.AdvancedSettings;
public static class ImportAdvancedSettingsProfileClass
{
    public static async Task ImportAdvancedSettingsAsync()
    {
        var farms = FarmHelperClass.GetAllCompleteFarms();
        var list = AdvancedSettingsProfileDocument.PopulateBlankSettings(farms);
        IDocumentImporter<AdvancedSettingsProfileDocument> db = new AdvancedSettingsProfileDatabase();
        await db.ImportAsync(list);
    }
}