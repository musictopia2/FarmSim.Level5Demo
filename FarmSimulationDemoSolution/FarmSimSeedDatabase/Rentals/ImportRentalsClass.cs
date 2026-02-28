namespace FarmSimSeedDatabase.Rentals;
public static class ImportRentalsClass
{
    public static async Task ImportRentalsAsync()
    {
        var farms = FarmHelperClass.GetAllCompleteFarms(); //i think this can do it to prevent errors.
        BasicList<RentalInstanceDocument> list = [];
        foreach (var farm in farms)
        {
            RentalInstanceDocument rental = new()
            {
                Farm = farm,
                Rentals = []
            };
            list.Add(rental);
        }
        IDocumentImporter<RentalInstanceDocument> db = new RentalInstanceDatabase();
        await db.ImportAsync(list);
    }
}