namespace FarmSimSeedDatabase.Scenarios;
internal static class PatchScenarioTimingAndRewardsClass
{
    public static async Task PatchScenariosAsync()
    {
        ScenarioProfileDatabase db = new();
        var docs = await db.LoadAllAsync();

        foreach (var doc in docs)
        {
            // Skip farms that truly have no scenario system
            if (doc.Scenario is null)
            {
                continue;
            }

            // Update ONLY the intended fields
            doc.Scenario.TimeBetween = ImportScenariosClass.TimeBetween;
            doc.Scenario.Rewards = ImportScenariosClass.Rewards;
        }

        await ((IDocumentImporter<ScenarioProfileDocument>)db).ImportAsync(docs);
    }
}
