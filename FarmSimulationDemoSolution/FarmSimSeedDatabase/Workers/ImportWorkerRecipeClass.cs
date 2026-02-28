namespace FarmSimSeedDatabase.Workers;
internal static class ImportWorkerRecipeClass
{
    public static async Task ImportWorkersAsync()
    {
        BasicList<WorkerRecipeDocument> list = [];
        list.AddRange(GetCountry());
        list.AddRange(GetTropical());
        IDocumentImporter<WorkerRecipeDocument> db = new WorkerRecipeDatabase();
        await db.ImportAsync(list);
    }
    private static BasicList<WorkerRecipeDocument> GetCountry()
    {
        BasicList<WorkerRecipeDocument> output = [];
        string theme = BuiltInThemesClass.Country;
        WorkerRecipeDocument worker;
        WorkerBenefit benefit;
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Bob,
            Details = "Increased Chance of Chives at Grandma's Glade",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.GrandmasGlade,
            Item = CountryItemList.Chives,
            ChanceModifier = 0.3
        };
        worker.Benefits.Add(benefit);
        //try without the bonus (if nothing is given and is not a normal benefit, then needs to be 1).
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Alice,
            Details = "Gets 1 strawberry at Grandma's Glade.",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.GrandmasGlade,
            Item = CountryItemList.Strawberry,
            Guarantee = true
        };
        worker.Benefits.Add(benefit);

        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Clara,
            Details = "Gets 1 carrot from the pond.",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Pond,
            Item = CountryItemList.Carrot,
            Guarantee = true
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Daniel,
            Details = "General Worker",
            Theme = theme
        };
        
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Emma,
            Details = "General Worker",
            Theme = theme
        };
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Mittens,
            Details = "Gets extra tin and trout",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Mines,
            Item = CountryItemList.Tin,
            GivesExtra = true,
            Guarantee = true
        };
        worker.Benefits.Add(benefit);
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Pond,
            Item = CountryItemList.Trout,
            GivesExtra = true,
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Whiskers,
            Details = "Gets extra mint and bass from the pond",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Pond,
            Item = CountryItemList.Bass,
            GivesExtra = true,
            Guarantee = true
        };
        worker.Benefits.Add(benefit);
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Pond,
            Item = CountryItemList.Mint,
            GivesExtra = true,
            Guarantee = true
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Baxter,
            Details = "Gets extra copper from the mines",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Mines,
            Item = CountryItemList.Cooper,
            GivesExtra = true,
            Guarantee = true
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        worker = new()
        {
            WorkerName = CountryWorkerListClass.Rusty,
            Details = "Gets extra quartz from the mines",
            Theme = theme
        };
        benefit = new()
        {
            Worksite = CountryWorksiteListClass.Mines,
            Item = CountryItemList.Quartz,
            GivesExtra = true,
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        return output;
    }
    private static BasicList<WorkerRecipeDocument> GetTropical()
    {
        BasicList<WorkerRecipeDocument> output = [];
        string theme = BuiltInThemesClass.Tropical;
        string general = "General Worker";
        WorkerRecipeDocument worker;
        BasicList<string> list =
            [
                TropicalWorkerListClass.George,
                TropicalWorkerListClass.Ethan,
                TropicalWorkerListClass.Fiona,
                TropicalWorkerListClass.Toby
            ];
        foreach (var item in list)
        {
            worker = new()
            {
                Theme = theme,
                Details = general,
                Benefits = [],
                WorkerName = item
            };
            output.Add(worker);
        }
        worker = new()
        {
            WorkerName = TropicalWorkerListClass.Luna,
            Theme = theme,
            Details = "Gives extra Jasmine at the hotsprings."
        };
        output.Add(worker);
        WorkerBenefit benefit;


        //BasicList<WorkerBenefit> benefits = [];
        benefit = new()
        {
            GivesExtra = true,
            Guarantee = true,
            Item = TropicalItemList.Jasmine,
            Worksite = TropicalWorksiteListClass.HotSprings,
        };
        worker.Benefits.Add(benefit);
        
        
        worker = new()
        {
            WorkerName = TropicalWorkerListClass.Zazu,
            Theme = theme,
            Details = "Gives extra Silver Ore at the smugglers cave"
        };


        benefit = new()
        {
            GivesExtra = true,
            Guarantee = true,
            Item = TropicalItemList.SilverOre,
            Worksite = TropicalWorksiteListClass.SmugglersCave
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        
        worker = new()
        {
            WorkerName = TropicalWorkerListClass.Kilo,
            Theme = theme,
            Details = "Gives extra Blue Crystal at the smugglers cave"
        };
        benefit = new()
        {
            GivesExtra = true,
            Guarantee = true,
            Item = TropicalItemList.BlueCrystal,
            Worksite = TropicalWorksiteListClass.SmugglersCave
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        worker = new()
        {
            WorkerName = TropicalWorkerListClass.Kai,
            Theme = theme,
            Details = "Gives extra Vanilla at the hot springs"
        };
        benefit = new()
        {
            GivesExtra = true,
            Guarantee = true,
            Item = TropicalItemList.Vanilla,
            Worksite = TropicalWorksiteListClass.HotSprings
        };
        worker.Benefits.Add(benefit);
        output.Add(worker);
        return output;
    }
}