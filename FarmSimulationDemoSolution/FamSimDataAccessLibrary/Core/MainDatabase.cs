namespace FamSimDataAccessLibrary.Core;
public static class MainDatabase
{
    public static string DatabasePath =>
       RepoDatabasePath.Get("FarmSimSqlite.db"); //decided to go ahead and skip 5 and make everything match again.
    public const string DatabaseName = "FarmSim";
    public static string AlternativePath { get; set; } = "";

    public static void DeleteFirst()
    {
        if (AlternativePath != "")
        {
            throw new CustomBasicException("For now, cannot delete alternative path.   Rethink later");
        }
        if (ff1.FileExists(DatabasePath) == false)
        {
            return;
        }
        ff1.DeleteFile(DatabasePath);
    }

    public static void Prep()
    {
        SqliteCreateDocumentDatabaseClass.RegisterCreatingDocumentDatabase();
        dd1.SQLiteConnector = new CustomSQLiteConnectionClass();
        if (string.IsNullOrWhiteSpace(AlternativePath))
        {
            bb1.SetupIConfiguration();
            return;
        }
        bb1.SetupAdvancedIConfiguration(config =>
        {
            config.Add(DocumentConnector.DocumentDatabaseSqlitePathOverride, AlternativePath);
        });
    }
}