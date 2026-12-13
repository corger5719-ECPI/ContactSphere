/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Represents the mailing address that belongs to a contact.
This class is a component of Contact (composition).
*/
namespace RolodexContacts;

public class Address
{
    public string Street { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }

    // An empty address is valid when the user skips all address fields.
    public Address() : this("", "", "", "")
    {
    }

    public Address(string street, string city, string state, string zipCode)
    {
        Street = street;
        City = city;
        State = state;
        ZipCode = zipCode;
    }

    public override string ToString()
    {
        string stateAndZip = $"{State} {ZipCode}".Trim();
        return string.Join(", ", new[] { Street, City, stateAndZip }
            .Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}
