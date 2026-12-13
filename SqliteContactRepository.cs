/*
Cora Germany
December 8, 2026
SDC320 Course Project, Week 5 (Final Phase)
Purpose: Stores Rolodex contacts in SQLite and rebuilds each contact's original type.
*/
using System.Data.SQLite;
using System.Globalization;
using System.Text.Json;

namespace RolodexContacts;

internal sealed class SqliteContactRepository : IContactRepository, IDisposable
{
    // Private access protects the connection from other classes; readonly prevents reassignment.
    private readonly SQLiteConnection connection = new("Data Source=rolodex.db;Version=3;");

    public void Initialize()
    {
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Contacts'";
        bool firstRun = Convert.ToInt32(command.ExecuteScalar()) == 0;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Contacts (
                ContactId INTEGER PRIMARY KEY,
                ContactType TEXT NOT NULL CHECK(ContactType IN ('Business','Family','Friend','Medical')),
                FirstName TEXT NOT NULL, LastName TEXT NOT NULL, Email TEXT, PhoneNumber TEXT,
                Address TEXT, Birthday TEXT, CompanyName TEXT, BusinessRelationship TEXT,
                Title TEXT, Specialty TEXT
            )
            """;
        command.ExecuteNonQuery();
        // Triggers log changes atomically with the contact operation, without copying personal details.
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS AuditLog (
                AuditId INTEGER PRIMARY KEY,
                ContactId INTEGER NOT NULL,
                Action TEXT NOT NULL CHECK(Action IN ('CREATE','UPDATE','DELETE')),
                EventUtc TEXT NOT NULL
            )
            """;
        command.ExecuteNonQuery();
        command.CommandText = """
            CREATE TRIGGER IF NOT EXISTS AuditCreate AFTER INSERT ON Contacts
            BEGIN
                INSERT INTO AuditLog(ContactId, Action, EventUtc)
                VALUES (NEW.ContactId, 'CREATE', strftime('%Y-%m-%dT%H:%M:%fZ','now'));
            END;
            CREATE TRIGGER IF NOT EXISTS AuditUpdate AFTER UPDATE ON Contacts
            BEGIN
                INSERT INTO AuditLog(ContactId, Action, EventUtc)
                VALUES (NEW.ContactId, 'UPDATE', strftime('%Y-%m-%dT%H:%M:%fZ','now'));
            END;
            CREATE TRIGGER IF NOT EXISTS AuditDelete AFTER DELETE ON Contacts
            BEGIN
                INSERT INTO AuditLog(ContactId, Action, EventUtc)
                VALUES (OLD.ContactId, 'DELETE', strftime('%Y-%m-%dT%H:%M:%fZ','now'));
            END;
            """;
        command.ExecuteNonQuery();
        if (firstRun)
            foreach (Contact sample in Program.SampleContacts())
                Insert(sample, transaction);
        transaction.Commit();
    }

    public long Add(Contact contact) => Insert(contact, null);

    private long Insert(Contact contact, SQLiteTransaction transaction)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Contacts (ContactId, ContactType, FirstName, LastName, Email, PhoneNumber, Address,
                                  Birthday, CompanyName, BusinessRelationship, Title, Specialty)
            VALUES ((SELECT MAX(COALESCE((SELECT MAX(ContactId) FROM Contacts),0), COALESCE((SELECT MAX(ContactId) FROM AuditLog),0))+1),@type,@first,@last,@email,@phone,@address,@birthday,@company,@relationship,@title,@specialty)
            """;
        Bind(command, contact);
        command.ExecuteNonQuery();
        contact.ContactId = connection.LastInsertRowId;
        return contact.ContactId;
    }

    public bool Update(Contact contact)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Contacts SET ContactType=@type, FirstName=@first, LastName=@last, Email=@email,
                PhoneNumber=@phone, Address=@address, Birthday=@birthday, CompanyName=@company,
                BusinessRelationship=@relationship, Title=@title, Specialty=@specialty WHERE ContactId=@id
            """;
        Bind(command, contact);
        command.Parameters.AddWithValue("@id", contact.ContactId);
        return command.ExecuteNonQuery() == 1;
    }

    private static void Bind(SQLiteCommand command, Contact contact)
    {
        // SQL parameters treat user input as data rather than executable SQL.
        void Set(string name, string value) =>
            command.Parameters.AddWithValue(name, string.IsNullOrEmpty(value) ? DBNull.Value : (object)value);
        var business = contact as BusinessContact;
        var medical = contact as MedicalContact;
        Set("@type", contact.TypeName);
        Set("@first", contact.FirstName);
        Set("@last", contact.LastName);
        Set("@phone", contact.Phone);
        Set("@email", contact.Email);
        // Keep all four editable address parts together in the design's single TEXT column.
        Set("@address", string.IsNullOrEmpty(contact.MailingAddress.ToString()) ? null :
            JsonSerializer.Serialize(contact.MailingAddress));
        Set("@birthday", (contact as FamilyContact)?.Birthday?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        Set("@company", business?.CompanyName ?? medical?.CompanyName);
        Set("@relationship", business?.BusinessRelationship);
        Set("@title", medical?.Title);
        Set("@specialty", medical?.Specialty);
    }

    public bool Delete(long id)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Contacts WHERE ContactId=@id";
        command.Parameters.AddWithValue("@id", id);
        return command.ExecuteNonQuery() == 1;
    }

    public List<Contact> GetAll() => ReadContacts("", null);

    public List<Contact> FindByInitial(char initial) =>
        ReadContacts("WHERE substr(LastName,1,1)=@value COLLATE NOCASE", initial.ToString());

    public Contact GetById(long id) => ReadContacts("WHERE ContactId=@value", id).FirstOrDefault();

    private List<Contact> ReadContacts(string condition, object value)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT * FROM Contacts {condition} ORDER BY LastName COLLATE NOCASE, FirstName COLLATE NOCASE, ContactId";
        if (value != null)
            command.Parameters.AddWithValue("@value", value);
        using var reader = command.ExecuteReader();
        var contacts = new List<Contact>();
        while (reader.Read())
            contacts.Add(ReadContact(reader));
        return contacts;
    }

    private static Contact ReadContact(SQLiteDataReader reader)
    {
        string Field(string name) => Convert.ToString(reader[name]);
        string first = Field("FirstName"), last = Field("LastName");
        string phone = Field("PhoneNumber"), email = Field("Email");
        string addressText = Field("Address");
        var address = addressText == "" ? new Address() : JsonSerializer.Deserialize<Address>(addressText);
        string date = Field("Birthday");
        DateTime? birthday = date == "" ? null : DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        Contact contact = Field("ContactType") switch
        {
            "Business" => new BusinessContact(first, last, phone, email, address, Field("CompanyName"), Field("BusinessRelationship")),
            "Family" => new FamilyContact(first, last, phone, email, address, birthday),
            "Friend" => new FriendContact(first, last, phone, email, address, birthday),
            "Medical" => new MedicalContact(first, last, phone, email, address, Field("Specialty"), Field("Title"), Field("CompanyName")),
            _ => throw new InvalidDataException("Unknown contact type in rolodex.db.")
        };
        contact.ContactId = Convert.ToInt64(reader["ContactId"]);
        return contact;
    }

    public void Dispose() => connection.Dispose();
}
