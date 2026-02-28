mm1.DeleteFirst();
mm1.Prep();
await ImportHelpers.ImportAllAsync();
//await ImportHelpers.ImportWihoutResettingsAsync();
Console.WriteLine("Completed");