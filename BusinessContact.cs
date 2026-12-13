/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Stores and displays the details for a business contact.
*/
namespace RolodexContacts;

public class BusinessContact : Contact
{
    public string CompanyName { get; set; }
    public string BusinessRelationship { get; set; }
    public override string TypeName => "Business";

    public BusinessContact(string firstName, string lastName, string phone,
        string email, Address address, string companyName = "", string businessRelationship = "")
        : base(firstName, lastName, phone, email, address)
    {
        CompanyName = companyName;
        BusinessRelationship = businessRelationship;
    }

    public override string GetAdditionalDetails()
    {
        return string.Join("; ", new[]
        {
            string.IsNullOrWhiteSpace(CompanyName) ? "" : $"Company: {CompanyName}",
            string.IsNullOrWhiteSpace(BusinessRelationship) ? "" : $"Relationship: {BusinessRelationship}"
        }.Where(detail => detail.Length > 0));
    }
}
