using ContactBook.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Data;

public class ContactBookDbContext : DbContext
{
    public ContactBookDbContext(DbContextOptions<ContactBookDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.ToTable("Contacts");

            entity.HasKey(contact => contact.Id);

            entity.Property(contact => contact.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(contact => contact.LastName)
                .HasMaxLength(100);

            entity.Property(contact => contact.Phone)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(contact => contact.Email)
                .HasMaxLength(150);
        });
    }
}
