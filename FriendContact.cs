/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Stores and displays the details for a friend contact.
*/
namespace RolodexContacts;

public class FriendContact : FamilyContact
{
    public override string TypeName => "Friend";

    public FriendContact(string firstName, string lastName, string phone,
        string email, Address address, DateTime? birthday = null)
        : base(firstName, lastName, phone, email, address, birthday)
    {
    }
}
