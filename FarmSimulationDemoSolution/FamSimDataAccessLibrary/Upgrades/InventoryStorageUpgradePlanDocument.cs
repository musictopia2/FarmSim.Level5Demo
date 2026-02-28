namespace FamSimDataAccessLibrary.Upgrades;
public class InventoryStorageUpgradePlanDocument
{
    public string ProfileId { get; set; } = "";
    public bool IsAutomated { get; set; }
    public BasicList<UpgradeTier> SiloUpgrades { get; init; } = [];
    public BasicList<UpgradeTier> BarnUpgrades { get; init; } = [];   
}