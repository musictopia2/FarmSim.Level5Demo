namespace FamSimDataAccessLibrary.Core;
internal static class RepoDatabasePath
{
    public static string Get(string dbFileName)
    {
        // Start from the running app folder (bin/Debug/netX.Y/...)
        var dir = new DirectoryInfo(AppContext.BaseDirectory);

        while (dir != null)
        {
            // Marker #1: Databases folder at repo root
            var databasesDir = Path.Combine(dir.FullName, "Databases");
            if (Directory.Exists(databasesDir))
            {
                var dbPath = Path.Combine(databasesDir, dbFileName);

                // No creating folders. If file doesn't exist yet, that's fine if you intend SQLite to create it.
                // But the folder must exist (it does, because Directory.Exists succeeded).
                return dbPath;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException(
            "Could not locate the repository root (no 'Databases' folder found above the app base directory). " +
            "Make sure you are running from inside the cloned repo and that the repo includes a top-level 'Databases' folder.");
    }
}