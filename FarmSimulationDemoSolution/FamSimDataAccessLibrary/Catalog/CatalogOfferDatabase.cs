namespace FamSimDataAccessLibrary.Catalog;
public class CatalogOfferDatabase() : ListDataAccess<CatalogOfferDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ICatalogDataSource,
    IDocumentImporter<CatalogOfferDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "CatalogOffer";
    async Task<BasicList<CatalogOfferModel>> ICatalogDataSource.GetCatalogAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Offers;
    }
    async Task<BasicList<CatalogOfferModel>> ICatalogDataSource.GetCatalogAsync(FarmKey farm, EnumCatalogCategory category)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Offers.Where(x => x.Category == category).ToBasicList();
    }
    Task IDocumentImporter<CatalogOfferDocument>.ImportAsync(BasicList<CatalogOfferDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}