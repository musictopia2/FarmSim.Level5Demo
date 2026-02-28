namespace FamSimDataAccessLibrary.Workers;
public class WorkerRecipeDatabase() : ListDataAccess<WorkerRecipeDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorkerRecipes,
    IDocumentImporter<WorkerRecipeDocument>
{
    private readonly FarmKey _farm;
    public WorkerRecipeDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkerRecipes";
    async Task<BasicList<WorkerRecipe>> IWorkerRecipes.GetWorkersAsync()
    {
        BasicList<WorkerRecipeDocument> list = await GetDocumentsAsync();
        BasicList<WorkerRecipe> output = [];
        list.ForConditionalItems(x => x.Theme == _farm.Theme, old =>
        {
            output.Add(new()
            {
                WorkerName = old.WorkerName,
                Benefits = old.Benefits,
                CurrentLocation = old.CurrentLocation,
                Details = old.Details,
                LockedLocation = old.LockedLocation,
                WorkerStatus = old.WorkerStatus
            });
        });
        return output;
    }
    Task IDocumentImporter<WorkerRecipeDocument>.ImportAsync(BasicList<WorkerRecipeDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    public async Task<BasicList<WorkerRecipeDocument>> GetWorkersAsync(string theme)
    {
        var list = await GetDocumentsAsync();
        return list.Where(x => x.Theme == theme).ToBasicList();
    }
}