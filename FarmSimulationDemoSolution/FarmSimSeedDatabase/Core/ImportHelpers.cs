using FarmSimSeedDatabase.Achievements;
using FarmSimSeedDatabase.AdvancedSettings;
using FarmSimSeedDatabase.Automation;
using FarmSimSeedDatabase.Balance;
using FarmSimSeedDatabase.Catalog;
using FarmSimSeedDatabase.Crops;
using FarmSimSeedDatabase.InstantUnlimited;
using FarmSimSeedDatabase.Progression;
using FarmSimSeedDatabase.Quests;
using FarmSimSeedDatabase.RandomChests;
using FarmSimSeedDatabase.Rentals;
using FarmSimSeedDatabase.Scenarios;
using FarmSimSeedDatabase.Store;
using FarmSimSeedDatabase.TimedBoosts;
using FarmSimSeedDatabase.Trees;
using FarmSimSeedDatabase.Upgrades;
using FarmSimSeedDatabase.Workers;
using FarmSimSeedDatabase.Workshops;
using FarmSimSeedDatabase.Worksites;
namespace FarmSimSeedDatabase.Core;

public static class ImportHelpers
{
    public static async Task ImportAllAsync()
    {
        await ImportStartClass.ImportStartAsync(); //done
        await ImportCatalogOfferClass.ImportCatalogAsync();
        await ImportOutputAugmentationClass.ImportOutputAugmentationAsync();
        await ImportInstantUnlimitedInstanceClass.ImportInstantUnlimitedAsync();
        await ImportTimedBoostProfileClass.ImportTimedBoostsAsync();
        await ImportInventoryStorageUpgradesClass.ImportInventoryStorageUpgradesAsync(); //this must be first now.  like the old recipes.
        await ImportInventoryStorageProfileClass.ImportInventoryProfilesAsync();
        await ImportLevelProgressionClass.ImportProgressionAsync();
        await ImportProgressionProfileClass.ImportProgressionAsync();
        await ImportCropProgressionClass.ImportCropsAsync();
        await ImportCropInstanceClass.ImportCropsAsync(); //done
        await ImportCropLevelClass.ImportCropsAsync();
        await ImportInventoryStockClass.ImportBeginningInventoryAmountsAsync(); //done
        await ImportTreeInstanceClass.ImportTreesAsync(); //done
        await ImportTreeLevelClass.ImportTreesAsync();
        await ImportAnimalProgressionClass.ImportAnimalsAsync();
        await ImportAnimalInstanceClass.ImportAnimalsAsync(); //done
        await ImportAnimalLevelClass.ImportAnimalsAsync();
        await ImportWorkshopCapacityUpgradesClass.ImportWorkshopsAsync();
        await ImportWorkshopProgressionClass.ImportWorkshopsAsync();
        await ImportWorkshopInstanceClass.ImportWorkshopsAsync(); //done
        await ImportWorkshopAdvancedRulesClass.ImportWorkshopsAsync();
        await ImportWorksiteInstanceClass.ImportWorksitesAsync(); //done
        await ImportWorkerRecipeClass.ImportWorkersAsync(); //done
        await ImportWorkerInstanceClass.ImportWorkersAsync();
        await ImportBalanceMultiplierClass.ImportBalanceMultiplierAsync(); //done
        await ImportStoreUiStateClass.ImportUiStoreStateAsync();
        await ImportResetQuestsClass.ResetQuestsAsync();
        await ImportScenariosClass.ImportScenariosAsync(); //when resetting back to factory, will not reset this one (for the coin farm).
        await ImportRentalsClass.ImportRentalsAsync();
        await ImportAdvancedUpgradesClass.ImportUpgradesAsync();
        await ImportRandomChestClass.ImportRandomChestsAsync();
        await ImportAchievementPlanClass.ImportAchievementsAsync();
        await ImportAchievmentProfileClass.ImportAchievementsAsync();
        await ImportAdvancedSettingsProfileClass.ImportAdvancedSettingsAsync();
        //the automation stuff now.
        await ImportTreeBaseRulesClass.ImportTreesAsync();
        await ImportCropBaseRulesClass.ImportCropsAsync();
        await ImportAnimalBaseRulesClass.ImportAnimalsAsync();
        await ImportWorkshopBaseRulesClass.ImportWorkshopsAsync();
        await ImportWorksiteBaseRulesClass.ImportWorksitesAsync();
        await ImportAdvancedUpgradesAutomationClass.ImportUpgradesAsync();
        await ImportGiftPlanClass.ImportGiftsAsync();
    }
    public static async Task ImportWihoutResettingsAsync()
    {
        await ImportCatalogOfferClass.ImportCatalogAsync();
        await ImportOutputAugmentationClass.ImportOutputAugmentationAsync();
        await ImportInventoryStorageUpgradesClass.ImportInventoryStorageUpgradesAsync();
        await ImportLevelProgressionClass.ImportProgressionAsync();
        await ImportCropProgressionClass.ImportCropsAsync();
        await ImportCropLevelClass.ImportCropsAsync();
        await ImportTreeLevelClass.ImportTreesAsync();
        await ImportAnimalProgressionClass.ImportAnimalsAsync();
        await ImportAnimalLevelClass.ImportAnimalsAsync();
        await ImportWorkshopCapacityUpgradesClass.ImportWorkshopsAsync();
        await ImportWorkshopAdvancedRulesClass.ImportWorkshopsAsync();
        await ImportWorkerRecipeClass.ImportWorkersAsync(); //done
        await ImportBalanceMultiplierClass.ImportBalanceMultiplierAsync(); //done
        await ImportStoreUiStateClass.ImportUiStoreStateAsync();
        await ImportRandomChestClass.ImportRandomChestsAsync();
        await ImportAchievementPlanClass.ImportAchievementsAsync();
        await ImportTreeBaseRulesClass.ImportTreesAsync();
        await ImportCropBaseRulesClass.ImportCropsAsync();
        await ImportAnimalBaseRulesClass.ImportAnimalsAsync();
        await ImportWorkshopBaseRulesClass.ImportWorkshopsAsync();
        await ImportWorksiteBaseRulesClass.ImportWorksitesAsync();
        await ImportAdvancedUpgradesAutomationClass.ImportUpgradesAsync();
        await ImportGiftPlanClass.ImportGiftsAsync();
    }


}
