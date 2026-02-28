namespace FamSimDataAccessLibrary.Automation.Animals;
public class AnimalAutomationStateDatabase(FarmKey farm) : ListDataAccess<AnimalAutomationStateDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAnimalAutomationProfile
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AnimalAutomationState";
    async Task<BasicList<AnimalAutomationStateModel>> IAnimalAutomationProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Animals;
    }
    async Task IAnimalAutomationProfile.SaveAsync(BasicList<AnimalAutomationStateModel> animals)
    {
        var list = await GetDocumentsAsync();
        if (list.HasAnyDocument(farm) == false)
        {
            AnimalAutomationStateDocument newItem = new()
            {
                Animals = animals,
                Farm = farm
            };
            list.Add(newItem);
        }
        else
        {
            list.GetSingleDocument(farm).Animals = animals;
        }
        await UpsertRecordsAsync(list);
    }
}