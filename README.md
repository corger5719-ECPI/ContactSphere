# Rolodex Contacts

A C# console application for managing business, family, friend, and medical contacts, by Cora Germany.

## Getting started

Install the .NET 8 SDK. Open a terminal in the project directory:

```sh
dotnet restore
dotnet build
dotnet run
```

The first run creates a local SQLite database with four fictional sample contacts. Use the same working directory for subsequent runs. No real contact data is included in the repository.

## Features

- Create, view, search by surname initial or ID, update, and delete contacts.
- Contact-specific business, birthday, and medical details.
- Persistent SQLite storage, including individual address fields stored as JSON.
- Input validation and deletion confirmation.
- Parameterized SQL queries, friendly database error messages, and a local audit trail.

## Object-oriented design

| Concept | Implementation |
|---|---|
| Abstraction | Abstract Contact class and IContactRepository interface |
| Inheritance | BusinessContact, FamilyContact, FriendContact and MedicalContact |
| Polymorphism | Overridden TypeName and GetAdditionalDetails methods |
| Composition | Contact contains an Address object |
| Constructors | Base and derived constructors, including overloaded Address and FamilyContact constructors |
| Encapsulation | Access specifiers, private repository state and internal contact ID setter |

## Security and privacy

The AuditLog table records contact ID, action and UTC timestamp for successful writes; SQLite triggers make logging atomic. It does not copy names, addresses or contact details. The database and its sidecar files are excluded by .gitignore. This is a local learning application, not a tamper-proof audit system: no authentication, encryption or HIPAA compliance is claimed. Use only fictional information for demonstrations.

## Requirements and implementation

See [Requirements and Implementation](REQUIREMENTS.md) for the rubric mapping, source code references, and terminal demonstration checklist.

## Demonstration

See [DEMO.md](DEMO.md) for the recording plan. A YouTube URL must be added after the recording is uploaded.

## Project Summary

I developed Rolodex Contacts to organize several types of contacts in one application. I began with the user interaction design, planned the class structure and implemented object-oriented concepts before adding SQLite persistence. During the final phase, I focused on validating data, protecting SQL statements from injection, recording database changes and handling errors. This project helped me understand how a user interface, classes and a database work together. In the future, I would explore automated C# tests, authentication and encrypted storage.
