namespace FarmSimSeedDatabase.Quests;
public static class ImportResetQuestsClass
{
    public static async Task ResetQuestsAsync()
    {
        var farms = FarmHelperClass.GetAllCompleteFarms(); //i think all need this too.
        BasicList<QuestProfileDocument> list = [];
        foreach (var farm in farms)
        {
            QuestProfileDocument document = new()
            {
                Farm = farm,
                Quests = []
            };
            list.Add(document);
        }
        IDocumentImporter<QuestProfileDocument> db = new QuestProfileDatabase();
        await db.ImportAsync(list);
    }
}