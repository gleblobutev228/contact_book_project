using Microsoft.EntityFrameworkCore;

namespace ContactBook.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        var options = new DbContextOptionsBuilder<ContactBookDbContext>()
            .UseSqlite(DatabasePaths.GetConnectionString())
            .Options;

        using var context = new ContactBookDbContext(options);
        context.Database.Migrate();
    }
}
