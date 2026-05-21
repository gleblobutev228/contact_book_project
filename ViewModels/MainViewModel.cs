using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactBook.Models;
using ContactBook.Services;

namespace ContactBook.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ContactService _contactService;

    [ObservableProperty]
    private ObservableCollection<Contact> _contacts = new();

    [ObservableProperty]
    private Contact? _selectedContact;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _phone = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public MainViewModel(ContactService contactService)
    {
        _contactService = contactService;
    }

    partial void OnSelectedContactChanged(Contact? value)
    {
        if (value is null)
        {
            ClearForm();
            return;
        }

        FirstName = value.FirstName;
        LastName = value.LastName;
        Phone = value.Phone;
        Email = value.Email;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var items = await _contactService.GetAllAsync();
        Contacts = new ObservableCollection<Contact>(items);
        StatusMessage = $"Загружено контактов: {Contacts.Count}";
    }

    [RelayCommand]
    private void NewContact()
    {
        SelectedContact = null;
        ClearForm();
        StatusMessage = "Новый контакт";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var contact = BuildContactFromForm();
        if (!TryValidate(contact, out var error))
        {
            StatusMessage = error;
            return;
        }

        if (SelectedContact is null || SelectedContact.Id == 0)
        {
            var created = await _contactService.AddAsync(contact);
            Contacts.Add(created);
            SelectedContact = created;
            StatusMessage = "Контакт добавлен";
        }
        else
        {
            contact.Id = SelectedContact.Id;
            await _contactService.UpdateAsync(contact);
            var index = Contacts.IndexOf(SelectedContact);
            if (index >= 0)
            {
                Contacts[index] = contact;
            }

            SelectedContact = contact;
            StatusMessage = "Контакт обновлён";
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedContact is null || SelectedContact.Id == 0)
        {
            StatusMessage = "Выберите контакт для удаления";
            return;
        }

        await _contactService.DeleteAsync(SelectedContact.Id);
        Contacts.Remove(SelectedContact);
        NewContact();
        StatusMessage = "Контакт удалён";
    }

    private Contact BuildContactFromForm()
    {
        return new Contact
        {
            Id = SelectedContact?.Id ?? 0,
            FirstName = FirstName.Trim(),
            LastName = LastName.Trim(),
            Phone = Phone.Trim(),
            Email = Email.Trim()
        };
    }

    private static bool TryValidate(Contact contact, out string error)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(contact);
        var isValid = Validator.TryValidateObject(
            contact,
            context,
            results,
            validateAllProperties: true);

        error = isValid
            ? string.Empty
            : string.Join(Environment.NewLine, results.Select(result => result.ErrorMessage));

        return isValid;
    }

    private void ClearForm()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
    }
}
