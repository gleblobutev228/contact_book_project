using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ContactBook.Data;


public class ContactBookDbContextFactory : IDesignTimeDbContextFactory<ContactBookDbContext>
{
    public ContactBookDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContactBookDbContext>();
        optionsBuilder.UseSqlite(DatabasePaths.GetConnectionString());
        return new ContactBookDbContext(optionsBuilder.Options);
    }
}
