namespace FamSimDataAccessLibrary.InstantUnlimited;
public class InstantUnlimitedInstanceDocument : IFarmDocumentModel, IFarmDocumentFactory<InstantUnlimitedInstanceDocument>
{
    public required FarmKey Farm { get; set; }
    public BasicList<UnlockModel> Items { get; set; } = [];

    public static InstantUnlimitedInstanceDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm
        };
    }
}