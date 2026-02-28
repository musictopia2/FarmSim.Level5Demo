namespace FarmSimSeedDatabase.Automation;
public static class ImportGiftPlanClass
{
    public static async Task ImportGiftsAsync()
    {
        BasicList<FarmKey> farms = FarmHelperClass.GetAllMainFarms();
        BasicList<GiftPlanDocument> list = [];
        var profiles = farms.GetProfiles();
        foreach (var profile in profiles)
        {
            GiftPlanDocument document = new()
            {
                ProfileId = profile,
                Plan = new()
                {
                    Amount = 200,
                    Frequency = TimeSpan.FromHours(23.5)
                }
            }; //for testing.  otherwise i can't prove whether this works.
            list.Add(document);
        }
        IDocumentImporter<GiftPlanDocument> db = new GiftPlanDatabase();
        await db.ImportAsync(list);
    }
}
