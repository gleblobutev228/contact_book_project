using System.IO;

namespace ContactBook.Data;

public static class DatabasePaths
{
    public static string GetDatabaseFilePath()
    {
        var folder = AppDomain.CurrentDomain.BaseDirectory;
        return Path.Combine(folder, "contactbook.db");
    }

    public static string GetConnectionString()
    {
        return $"Data Source={GetDatabaseFilePath()}";
    }
}
