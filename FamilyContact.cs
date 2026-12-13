/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Stores and displays the details for a family contact.
*/
namespace RolodexContacts;

public class FamilyContact : Contact
{
    public DateTime? Birthday { get; set; }
    public override string TypeName => "Family";

    // This overload is for a family contact with no birthday entered.
    public FamilyContact(string firstName, string lastName, string phone,
        string email, Address address)
        : this(firstName, lastName, phone, email, address, null)
    {
    }

    public FamilyContact(string firstName, string lastName, string phone,
        string email, Address address, DateTime? birthday)
        : base(firstName, lastName, phone, email, address)
    {
        Birthday = birthday;
    }

    public override string GetAdditionalDetails()
    {
        return Birthday.HasValue ? $"Birthday: {Birthday.Value:yyyy-MM-dd}" : "";
    }
}
