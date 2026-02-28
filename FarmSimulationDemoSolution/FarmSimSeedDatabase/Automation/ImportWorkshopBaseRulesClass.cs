
namespace FarmSimSeedDatabase.Automation;
public static class ImportWorkshopBaseRulesClass
{
    public static async Task ImportWorkshopsAsync()
    {
        BasicList<WorkshopBaseRuleDocument> list = [];
        IDocumentImporter<WorkshopBaseRuleDocument> db = new WorkshopBaseRuleDatabase();
        WorkshopBaseRuleDocument document = new()
        {
            Rules = GetCountryWorkshops(),
            Theme = BuiltInThemesClass.Country
        };
        list.Add(document);
        document = new()
        {
            Rules = GetTropicalWorkshops(),
            Theme = BuiltInThemesClass.Tropical
        };
        list.Add(document);
        await db.ImportAsync(list);
    }
    private static BasicList<WorkshopItemBaseRuleModel> GetCountryWorkshops()
    {
        BasicList<WorkshopItemBaseRuleModel> output = [];
        WorkshopItemBaseRuleModel rule = new()
        {
            CraftedItem = CountryItemList.Biscuit,
            StartingQueueCount = 40
        };
        output.Add(rule);
        rule = new()
        {
           CraftedItem = CountryItemList.ApplePie,
            StartingQueueCount = 40
        };
        output.Add(rule);

        rule = new()
        {
            CraftedItem = CountryItemList.Flour,
            StartingQueueCount = 100
        };
        output.Add(rule);

        rule = new()
        {
            CraftedItem = CountryItemList.Sugar,
            StartingQueueCount = 50
        };
        output.Add(rule);
        BasicList<string> smallest =
            [
                CountryItemList.CarrotCake,
                CountryItemList.StrawberryShortCake,
                CountryItemList.Socks,
                CountryItemList.Trousers,
                CountryItemList.Blanket
            ];
        foreach (var item in smallest)
        {
            output.Add(new()
            {
                CraftedItem = item,
                StartingQueueCount = 10
            });
        }
        rule = new()
        {
            CraftedItem = CountryItemList.BlackberryTart,
            StartingQueueCount = 30
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = CountryItemList.Butter,
            StartingQueueCount = 20 //can upgrade anyways.
        };
        output.Add(rule);

        rule = new()
        {
            CraftedItem = CountryItemList.HerbButter,
            StartingQueueCount = 20
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = CountryItemList.PeachYogurt,
            StartingQueueCount = 30
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = CountryItemList.FarmersSoup,
            StartingQueueCount = 25
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = CountryItemList.GranolaBar,
            StartingQueueCount = 20
        };
        output.Add(rule);
        return output;
    }
    private static BasicList<WorkshopItemBaseRuleModel> GetTropicalWorkshops()
    {
        BasicList<WorkshopItemBaseRuleModel> output = [];
        WorkshopItemBaseRuleModel rule = new()
        {
            CraftedItem = TropicalItemList.PineappleSmoothie,
            StartingQueueCount = 60
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.PinaColada,
            StartingQueueCount = 30
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.SteamedRice,
            StartingQueueCount = 100
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.FishRoll,
            StartingQueueCount = 40
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.CrabRoll,
            StartingQueueCount = 30
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.EggRoll,
            StartingQueueCount = 20
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.GrilledCrab,
            StartingQueueCount = 40
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.SearedFish,
            StartingQueueCount = 40
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.FriedRice,
            StartingQueueCount = 20
        };
        output.Add(rule);

        rule = new()
        {
            CraftedItem = TropicalItemList.OrchidPerfume,
            StartingQueueCount = 25
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.SugarScrub,
            StartingQueueCount = 30
        };
        output.Add(rule);
        rule = new()
        {
            CraftedItem = TropicalItemList.CoconutOil,
            StartingQueueCount = 15
        };
        output.Add(rule);

        rule = new()
        {
            CraftedItem = TropicalItemList.Sugar,
            StartingQueueCount = 15
        };
        output.Add(rule);

        

        BasicList<string> smallest =
            [
                TropicalItemList.MangoJuice,
                TropicalItemList.CrabBites,
                TropicalItemList.ScentedSoap,
                TropicalItemList.TruffleFries,
                TropicalItemList.Ceviche
            ];
        foreach (var item in smallest)
        {
            output.Add(new()
            {
                CraftedItem = item,
                StartingQueueCount = 10
            });
        }
        return output;
    }
}