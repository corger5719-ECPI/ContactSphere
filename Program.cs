/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Starts the Rolodex console menu and loads four sample contacts.
*/
using System.Data.SQLite;

namespace RolodexContacts;

internal static class Program
{
    public static void Main()
    {
        try
        {
            using var repository = new SqliteContactRepository();
            repository.Initialize();
            new RolodexMenu(repository).Run();
        }
        catch (SQLiteException)
        {
            Console.Error.WriteLine("Unable to open or initialize the Rolodex database.");
            Environment.ExitCode = 1;
        }
    }

    internal static IEnumerable<Contact> SampleContacts()
    {
        // Each contact has its own Address object.
        yield return new BusinessContact("Alan", "Brooks", "757-555-0101",
            "alan@example.com", new Address("100 Harbor Way", "Newport News", "VA", "23601"),
            "Harbor Logistics", "Vendor");
        yield return new FamilyContact("Maria", "Davis", "757-555-0102",
            "maria@example.com", new Address("28 Oak Lane", "Hampton", "VA", "23666"),
            new DateTime(1985, 4, 18));
        yield return new FriendContact("Janet", "Lewis", "757-555-0103",
            "janet@example.com", new Address("17 Pine Street", "Williamsburg", "VA", "23185"),
            new DateTime(1990, 6, 12));
        yield return new MedicalContact("Priya", "Patel", "757-555-0104",
            "priya@example.com", new Address("55 Wellness Drive", "Newport News", "VA", "23606"),
            "Family Medicine", "Physician", "Harbor Family Practice");
    }
}
