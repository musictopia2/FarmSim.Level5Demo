namespace FarmSimSeedDatabase.Progression;
public static class ImportProgressionProfileClass
{
    public static async Task ImportProgressionAsync()
    {
        var farms = FarmHelperClass.GetAllBaselineFarms();
        IDocumentImporter<ProgressionProfileDocument> db = new ProgressionProfileDatabase();
        BasicList<ProgressionProfileDocument> list = [];
        foreach (var farm in farms)
        {
            list.Add(new()
            { 
                Farm = farm,
                PointsThisLevel = 0,
                Level = 1
            }
            );
        }
        list.AddRange(ProgressionProfileDocument.PopulateEmptyForCoins());
        await db.ImportAsync(list);
    }
}