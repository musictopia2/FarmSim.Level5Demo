namespace FamSimDataAccessLibrary.Crops;
public class CropInstanceDatabase() : ListDataAccess<CropInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ICropRepository,
    IDocumentImporter<CropInstanceDocument>
{
    private readonly FarmKey _farm;
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "CropInstances";
    public CropInstanceDatabase(FarmKey farm) :this()
    {
        _farm = farm;
    }
    Task IDocumentImporter<CropInstanceDocument>.ImportAsync(BasicList<CropInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }

    async Task<CropSystemState> ICropRepository.LoadAsync()
    {
        CropSystemState output = new();
        var firsts = await GetDocumentsAsync();
        var document = firsts.GetSingleDocument(_farm);
        output.Crops = document.Crops;
        output.Slots = document.Slots;
        return output;
    }

    async Task ICropRepository.SaveAsync(CropSystemState state)
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);

        item.Slots = state.Slots;
        item.Crops = state.Crops;
        await UpsertRecordsAsync(list);

    }
}