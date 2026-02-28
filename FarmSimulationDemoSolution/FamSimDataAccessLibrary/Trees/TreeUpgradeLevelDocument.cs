namespace FamSimDataAccessLibrary.Trees;
public class TreeUpgradeLevelDocument : IFarmDocumentModel
{
    public FarmKey Farm { get; set; }
    public BasicList<TreeUpgradeTierRule> Rules { get; set; } = [];
}