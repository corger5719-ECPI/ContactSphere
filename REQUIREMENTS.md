# Rolodex Contacts — Requirements and Implementation

**Developer:** Cora Germany  
**Final phase:** December 12, 2026

## Problem and solution

Contact details are often scattered across notes, phone books and separate lists. Rolodex Contacts provides one local, menu-driven application for organizing business, family, friend and medical contacts. SQLite retains records when the application closes, and the user can locate contacts by ID or surname initial, edit their information, and remove outdated entries.

## Design-to-implementation traceability

| Rubric / requirement | Design decision | Source code / implementation | Demonstration evidence to capture |
|---|---|---|---|
| P.01 Overview (15) | Manage several contact categories in a single application | README.md, Program.cs, Contact.cs | Explain the problem, solution and features |
| P.02 Documentation (10) | Connect interaction design to classes and persistence | REQUIREMENTS.md, README.md, class headers, DEMO.md | Original Week 1 and Week 2 documents and five-minute recording |
| P.03 Input/output (15) | Numbered terminal menu; validate inputs; display results | RolodexMenu.cs: Run, ReadInput, ReadField, PrintTable | Menu, contact entry, invalid email, alphabetical output |
| P.04 Abstract class (part of 15) | Share common contact features | Contact.cs: abstract Contact, TypeName, GetAdditionalDetails | Show Contact and a derived contact |
| P.04 Composition | Separate address data from contact | Contact.MailingAddress and Address.cs | Show Address object and address output |
| P.04 Polymorphism and inheritance | Each category supplies its own details | BusinessContact.cs, FamilyContact.cs, FriendContact.cs, MedicalContact.cs | Show overridden methods and different contact results |
| P.04 Constructors | Initialize objects consistently | Contact protected constructor; Address and FamilyContact constructor overloads | Show base and derived constructor calls |
| P.05 Access specifiers (10) | Restrict implementation details | public Contact; protected Contact constructor; internal RolodexMenu; private repository connection | Highlight public, protected, private, internal |
| P.06 CRUD (15) | Store and retrieve records through repository | SqliteContactRepository.cs: Add/Insert, GetAll/GetById/FindByInitial, Update, Delete | Create, read, update and delete a fictional record, then restart |
| P.07 Files (10) | Clear names, minimal local artifacts | C# files, RolodexContacts.csproj, README.md, REQUIREMENTS.md, DEMO.md, .gitignore | Show final GitHub repository and actual video link |
| P.08 Communication (10) | Clear prompts, comments and professional project summary | README.md; class headers; menu messages | Professional spoken walkthrough |

## Terminal demonstration checklist

Use only fictional information. Capture actual terminal output or record the terminal during the video. The following are test instructions, not fabricated execution results.

| Menu input | Expected result |
|---|---|
| 2 | Four sample contacts on a fresh first run, sorted by last name |
| 1, then 1 | Adds a business contact after requesting its fields |
| Invalid email, then valid email | Friendly validation message, followed by successful entry |
| 3, then surname initial | Matching contacts shown |
| 4, then assigned contact ID | Individual contact displayed |
| 5, then assigned ID | User can change a field; Enter preserves existing values |
| 6, then assigned ID, then n | Contact remains unchanged |
| 6, then assigned ID, then y | Contact is removed after confirmation |
| 0, then dotnet run | Persisted changes remain after restart |

## Security and data integrity

- Parameter binding separates SQL statements from input.
- Input validation rejects invalid contact fields and future birthdays.
- SQLite triggers record successful CREATE, UPDATE and DELETE events with contact IDs and UTC timestamps in AuditLog.
- The database and its sidecar files are excluded from source control; the database is not encrypted and the audit log is not tamper-proof.
- Database errors produce friendly messages rather than exposing raw exception details.

## Verification and submission

SQLite statements were tested independently for CRUD, initial search, literal handling of SQL-like input, audit events and transaction rollback. A .NET 8 build and end-to-end run must still be verified. Record the actual execution, upload to YouTube, and replace the placeholder in DEMO.md with the real video URL. Link the video in README.md above Project Summary.

Use the portfolio title **Rolodex Contacts**. The instructor's latest instructions specify a tag named "Phase #3"; Git ref names cannot contain spaces. Confirm the exact accepted spelling and whether the existing earlier Phase#3 tag should remain untouched before publishing. The earlier final-phase assignment called for Final-Phase. Do not overwrite an existing historical tag.

Verify the instructor's collaborator username and repository access. Submit the verified URL of the required tagged revision on the student's own GitHub account.
