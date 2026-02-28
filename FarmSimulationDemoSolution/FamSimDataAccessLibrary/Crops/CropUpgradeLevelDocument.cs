namespace FamSimDataAccessLibrary.Crops;
public class CropUpgradeLevelDocument : IFarmDocumentModel
{
    public FarmKey Farm { get; set; }
    public BasicList<CropUpgradeTierRule> Rules { get; set; } = [];
}