namespace FamSimDataAccessLibrary.Progression;
public class CropProgressionPlanDocument : IFarmDocumentModel, IFarmDocumentFactory<CropProgressionPlanDocument>
{
    required public FarmKey Farm { get; set; }
    public BasicList<int> SlotLevelRequired { get; set; } = [];
    public BasicList<ItemUnlockRule> UnlockRules { get; set; } = [];
    public static CropProgressionPlanDocument CreateEmpty(FarmKey farm) => new()
    {
        Farm = farm
    };
}