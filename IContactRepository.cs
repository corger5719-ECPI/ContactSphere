/*
Cora Germany
December 8, 2026
SDC320 - Course Project Week 5 (Final Phase): Rolodex Contacts Application
Purpose: Defines the contact operations used by the menu.
*/
namespace RolodexContacts;

internal interface IContactRepository
{
    void Initialize();
    long Add(Contact contact);
    List<Contact> GetAll();
    List<Contact> FindByInitial(char initial);
    Contact GetById(long id);
    bool Update(Contact contact);
    bool Delete(long id);
}
