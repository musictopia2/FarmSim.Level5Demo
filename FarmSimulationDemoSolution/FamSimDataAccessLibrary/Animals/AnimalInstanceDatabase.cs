namespace FamSimDataAccessLibrary.Animals;
public class AnimalInstanceDatabase() : ListDataAccess<AnimalInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAnimalRepository,
    IDocumentImporter<AnimalInstanceDocument>
{
    private readonly FarmKey _farm;
    public AnimalInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AnimalInstances";
    Task IDocumentImporter<AnimalInstanceDocument>.ImportAsync(BasicList<AnimalInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    public async Task<BasicList<AnimalInstanceDocument>> LoadAllAsync()
    {
        var output = await GetDocumentsAsync();
        return output;
    }
    async Task<BasicList<AnimalAutoResumeModel>> IAnimalRepository.LoadAsync()
    {
        var firsts = await GetDocumentsAsync();
        BasicList<AnimalAutoResumeModel> output = firsts.GetSingleDocument(_farm).Animals;
        return output;
    }
    async Task IAnimalRepository.SaveAsync(BasicList<AnimalAutoResumeModel> animals)
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        item.Animals = animals;
        await UpsertRecordsAsync(list);
    }
}