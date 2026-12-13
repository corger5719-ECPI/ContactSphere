/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Stores contacts in a list while the application runs.
*/
namespace RolodexContacts;

internal class InMemoryContactRepository : IContactRepository
{
    private readonly List<Contact> contacts = new();
    private long nextId = 1;

    public void Initialize()
    {
        // The list is ready when the repository is created.
    }

    public long Add(Contact contact)
    {
        if (contacts.Contains(contact))
        {
            throw new ArgumentException("That contact is already in the Rolodex.", nameof(contact));
        }

        contact.ContactId = nextId++;
        contacts.Add(contact);
        return contact.ContactId;
    }

    public List<Contact> GetAll()
    {
        return contacts.OrderBy(contact => contact.LastName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(contact => contact.FirstName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(contact => contact.ContactId)
            .ToList();
    }

    public List<Contact> FindByInitial(char initial)
    {
        return GetAll()
            .Where(contact => contact.LastName.StartsWith(initial.ToString(), StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public Contact GetById(long id)
    {
        return contacts.Find(contact => contact.ContactId == id);
    }

    public bool Update(Contact contact)
    {
        int index = contacts.FindIndex(savedContact => savedContact.ContactId == contact.ContactId);
        if (index < 0)
        {
            return false;
        }

        contacts[index] = contact;
        return true;
    }

    public bool Delete(long id)
    {
        return contacts.RemoveAll(contact => contact.ContactId == id) > 0;
    }
}
