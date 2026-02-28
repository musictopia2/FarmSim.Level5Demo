namespace FarmSimSeedDatabase.Scenarios;
internal static class ImportScenariosClass
{

    internal static TimeSpan TimeBetween => TimeSpan.FromHours(20);
    internal static int Rewards => 500; //decided to allow 
    public static async Task ImportScenariosAsync()
    {
        var farms = FarmHelperClass.GetAllBaselineFarms();
        BasicList<ScenarioProfileDocument> list = [];
        foreach (var farm in farms)
        {
            ScenarioProfileDocument doc = new()
            {
                Farm = farm
            };
            list.Add(doc);
        }
        farms = FarmHelperClass.GetAllCoinFarms();
        foreach (var farm in farms)
        {
            ScenarioProfileModel scenario = new()
            {
                TimeBetween = TimeBetween,
                Status = EnumScenarioStatus.None,
                Tasks = [],
                LastCompleted = null,
                Rewards = Rewards //decided to set at 500.
            };
            list.Add(new()
            {
                Farm = farm,
                Scenario = scenario
            });
        }
        IDocumentImporter<ScenarioProfileDocument> db = new ScenarioProfileDatabase();
        await db.ImportAsync(list);
    }
}
