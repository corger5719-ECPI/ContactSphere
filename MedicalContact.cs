/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Stores and displays the details for a medical contact.
*/
namespace RolodexContacts;

public class MedicalContact : Contact
{
    public string Specialty { get; set; }
    public string Title { get; set; }
    public string CompanyName { get; set; }
    public override string TypeName => "Medical";

    public MedicalContact(string firstName, string lastName, string phone,
        string email, Address address, string specialty = "", string title = "", string companyName = "")
        : base(firstName, lastName, phone, email, address)
    {
        Specialty = specialty;
        Title = title;
        CompanyName = companyName;
    }

    public override string GetAdditionalDetails()
    {
        return string.Join("; ", new[]
        {
            string.IsNullOrWhiteSpace(Title) ? "" : $"Title: {Title}",
            string.IsNullOrWhiteSpace(CompanyName) ? "" : $"Company: {CompanyName}",
            string.IsNullOrWhiteSpace(Specialty) ? "" : $"Specialty: {Specialty}"
        }.Where(detail => detail.Length > 0));
    }
}
