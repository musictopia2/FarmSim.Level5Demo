namespace FamSimDataAccessLibrary.Animals;
public class AnimalUpgradeLevelDocument : IFarmDocumentModel
{
    public FarmKey Farm { get; set; }
    public BasicList<AnimalUpgradeTierRule> Rules { get; set; } = [];
}