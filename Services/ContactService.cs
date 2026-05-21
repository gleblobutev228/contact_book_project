using ContactBook.Data;
using ContactBook.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Services;

public class ContactService
{
    private ContactBookDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ContactBookDbContext>()
            .UseSqlite(DatabasePaths.GetConnectionString())
            .Options;

        return new ContactBookDbContext(options);
    }

    public async Task<List<Contact>> GetAllAsync()
    {
        await using var context = CreateContext();
        return await context.Contacts
            .AsNoTracking()
            .OrderBy(contact => contact.LastName)
            .ThenBy(contact => contact.FirstName)
            .ToListAsync();
    }

    public async Task<Contact> AddAsync(Contact contact)
    {
        await using var context = CreateContext();
        context.Contacts.Add(contact);
        await context.SaveChangesAsync();
        return contact;
    }

    public async Task UpdateAsync(Contact contact)
    {
        await using var context = CreateContext();
        context.Contacts.Update(contact);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = CreateContext();
        var contact = await context.Contacts.FindAsync(id);
        if (contact is null)
        {
            return;
        }

        context.Contacts.Remove(contact);
        await context.SaveChangesAsync();
    }
}
