/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Base class holding details shared by all contact types.
Its Address property demonstrates composition (a Contact HAS an Address).
*/
namespace RolodexContacts;

public abstract class Contact
{
    // The public getter lets the menu display the ID. The internal setter lets project code assign it.
    public long ContactId { get; internal set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public Address MailingAddress { get; set; }

    // Abstraction lets the menu handle any Contact while each subclass supplies its own details.
    public abstract string TypeName { get; }
    public abstract string GetAdditionalDetails();

    // Derived constructors call this protected constructor to initialize the shared fields.
    protected Contact(string firstName, string lastName, string phone,
        string email, Address mailingAddress)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Email = email;
        // Composition: a Contact stores an Address object.
        MailingAddress = mailingAddress;
    }

    public override string ToString()
    {
        string details = GetAdditionalDetails();
        return $"ID: {ContactId}\nType: {TypeName}\nName: {LastName}, {FirstName}" +
               $"\nPhone: {Phone}\nEmail: {Email}" +
               $"\nAddress: {MailingAddress}" +
               (string.IsNullOrWhiteSpace(details) ? "" : $"\n{details}");
    }
}
