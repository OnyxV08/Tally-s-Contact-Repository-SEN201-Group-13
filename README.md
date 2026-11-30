# Digital Contact Book (C# Windows Forms)

**SEN201 Group 13 — C# Software Engineering Group Project**

Design and development of a Digital Contact Book using C# Windows Forms.

## Table of Contents

- [Project Overview](#project-overview)
- [Features](#features)
- [Group Members](#group-members)
- [Technology Stack](#technology-stack)
- [Project Planning and Feasibility](#project-planning-and-feasibility)
- [Software Requirements](#software-requirements)
- [System Design](#system-design)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [User Workflow](#user-workflow)
- [Verification and Testing](#verification-and-testing)
- [Team Responsibilities and Schedule](#team-responsibilities-and-schedule)
- [Known Limitations and Future Work](#known-limitations-and-future-work)
- [Submission Checklist](#submission-checklist)

## Project Overview

This repository documents the planning, requirements, modelling, design, implementation approach and verification plan for a Digital Contact Book developed as a C# Software Engineering group project. The project follows the full software lifecycle: planning and feasibility, requirements engineering, system modelling, architecture and design, implementation, testing and validation, and final documentation.

Contact details are often scattered across paper notebooks, phone notes and separate files, which makes them difficult to locate, update and maintain. The Digital Contact Book provides one organised local location for contact records and the basic contact-management operations (create, view, search, edit and delete).

The application is a single-user Windows desktop GUI built with C# Windows Forms. Records are persisted locally in a JSON file so they remain available after the application is closed and reopened.

**Aim:** To design and implement a user-friendly C# desktop application for managing contact information.

## Features

- Add contact records with a full name and phone number (required), plus optional email, address and notes.
- Display saved contacts in an organised table with a record count.
- Search contacts by name, phone number or email address.
- Mark contacts as favorites from the contact list or table, then browse them in the Favorites section.
- Create multiple named contact groups, assign contacts to one or more groups, and edit group membership later.
- Edit and delete selected contacts; deletion requires confirmation.
- Validate required fields, phone number length (7–15 digits) and email format.
- Prevent duplicate phone numbers across records.
- Clear the search term to display all records.
- Save and load contacts automatically using local JSON storage.
- Apply object-oriented programming and separation of concerns across layers.

## Group Members

| S/N | Name | Matriculation Number | Assigned Role |
| --- | --- | --- | --- |
| 1 | Harmonie | To be provided | Project Manager / Requirements Analyst / Report Coordinator |
| 2 | Victor | 25120111002 | System Modeller / UI Designer |
| 3 | Chianugo | To be provided | C# Developer / Data Management / Testing Lead |

> Matriculation numbers have not yet been supplied and must be inserted before submission.

## Technology Stack

| Item | Choice |
| --- | --- |
| Language | C# |
| Framework | .NET 8 Windows Forms |
| IDE | Visual Studio 2022 with the .NET desktop development workload |
| Operating system | Windows 11 |
| Data storage | Local JSON file (`contacts.json`) |
| Version control | Git / GitHub |

## Project Planning and Feasibility

### Scope

**Included:** adding, viewing, searching, editing and deleting contacts; validating names, phone numbers and optional email addresses; preventing duplicate phone numbers; and saving/loading records with local JSON storage. The first version is a single-user desktop application.

**Out of scope:** cloud synchronisation, multi-user accounts, encrypted synchronisation, contact import/export and mobile applications.

### Methodology

An Agile incremental approach is used, with review and testing at the end of each increment:

| Increment | Main activities | Deliverable |
| --- | --- | --- |
| 1 – Initiation | Scope, feasibility, risks, roles and requirements | Project plan and SRS |
| 2 – Analysis/design | UML diagrams, architecture and interface layout | Design specification |
| 3 – Build | WinForms interface, classes and JSON persistence | Working application |
| 4 – Verification | Integration, system and acceptance tests; corrections | Test log and final release |

### Feasibility

| Area | Assessment |
| --- | --- |
| Technical | Feasible — C#, Visual Studio 2022, .NET 8 Windows Forms and JSON storage suit a small Windows desktop application. The .NET desktop development workload must be installed. |
| Operational | Feasible — users interact through forms, buttons, a search field and a contact table; no command-line knowledge is required. |
| Schedule | Feasible as a small academic project with weekly reviews; proposed duration is three weeks, with actual dates agreed by the group. |
| Economic | Low-cost — student computers and free development tools are sufficient; no paid hosting or database server is required. |

### Risk management

| Risk | Effect | Mitigation |
| --- | --- | --- |
| Accidental data loss or file corruption | Saved contacts may be unavailable | Use a safe file-writing approach and advise users to back up the local data file. |
| Invalid user input | Incorrect or incomplete records | Validate required fields, phone number and email format. |
| Duplicate phone numbers | Confusing duplicate records | Reject a phone number already assigned to another contact. |
| Merge or integration conflicts | Delays or broken build | Use Git branches, small commits and regular integration. |
| Time constraints | Incomplete submission | Follow the agreed schedule and prioritise required features. |
| Unverified test claims | Inaccurate report | Record actual outputs only after executing each test. |

## Software Requirements

### Intended users

An individual using a Windows computer who needs to maintain a personal list of contact details. The initial release has no separate user accounts or administrator roles.

### Functional requirements

| ID | Requirement | Description |
| --- | --- | --- |
| FR01 | Add contact | Create a contact with a full name and phone number, plus optional email, address and notes. |
| FR02 | View contacts | Display saved contacts in a table. |
| FR03 | Search contact | Search the name, phone number and email fields. |
| FR04 | Edit contact | Update a selected contact. |
| FR05 | Delete contact | Ask for confirmation before deleting a selected contact. |
| FR06 | Save contacts | Persist contact records in a local JSON file. |
| FR07 | Load contacts | Load saved contacts when the application starts. |
| FR08 | Validate input | Require a name and phone number and validate phone/email formats. |
| FR09 | Prevent duplicate phone | Reject a phone number already assigned to another record. |
| FR10 | Clear search | Clear the search term and display all records. |

### Non-functional requirements

| ID | Requirement | Description |
| --- | --- | --- |
| NFR01 | Usability | The interface should be understandable and consistent. |
| NFR02 | Performance | Search and display operations should respond promptly for ordinary personal contact lists. |
| NFR03 | Reliability | Saved data should be reloaded on restart, provided the data file is valid and accessible. |
| NFR04 | Data integrity | Each contact has a unique identifier and required fields are validated. |
| NFR05 | Maintainability | UI, business logic, models and data access are separated. |
| NFR06 | Compatibility | Targets Windows with the .NET 8 desktop runtime. |
| NFR07 | Privacy | Data is stored locally on the user's Windows profile and is not transmitted to a server. |

### Use-case scenarios

| Use case | Precondition | Main flow | Outcome |
| --- | --- | --- | --- |
| Add contact | Application is open | Select Add Contact, enter details and save. | Validated contact is stored and shown. |
| Search contact | Application is open | Type a name, phone or email fragment. | Matching contacts are displayed. |
| Edit contact | A contact is selected | Select Edit, change fields and save. | Existing record is updated. |
| Delete contact | A contact is selected | Select Delete and confirm. | Selected record is removed from storage. |
| Load contacts | Application starts | Repository reads the local JSON file. | Previously saved records appear. |

## System Design

### Models

- **Use Case:** Actor — User. Use cases — Add Contact, View Contacts, Search Contact, Edit Contact, Delete Contact, Save Contacts, Load Contacts. The user interacts with the Digital Contact Book to perform all contact-management functions.
- **Class model:**

  | Class | Key attributes | Operations / responsibility |
  | --- | --- | --- |
  | `Contact` | Id, FullName, PhoneNumber, Email, Address, Notes | Represents one contact record. |
  | `ContactManager` | Repository reference; in-memory contact collection | AddContact, GetAllContacts, SearchContacts, UpdateContact, DeleteContact; validates business rules. |
  | `ContactRepository` | Local JSON file path | LoadContacts and SaveContacts; handles persistence. |
  | `MainForm` | ContactManager, search field, contact grid | Displays records and routes user actions to the manager. |
  | `ContactEditorForm` | Contact input controls | Collects and returns contact details for adding or editing. |

- **Sequence (Add Contact):** open the editor and enter details → check required fields → return the `Contact` to `MainForm` → call `ContactManager.AddContact` → validate fields and check for a duplicate phone number → add the contact and call `ContactRepository.SaveContacts` → refresh the list and show a success message.
- **Activity:** start → load saved records → display list → choose an operation. Add: enter and validate, then save. Search: enter a keyword and show matches. Edit: select, change, validate and save. Delete: select, confirm and remove. Return to the list after each operation; exit closes the application.
- Diagrams (Use Case, Class, Sequence, Activity and Architecture) should be exported as clear images for the final submission if diagram images are required instead of textual sources.

### Architecture

| Layer | Component | Responsibility |
| --- | --- | --- |
| Presentation | Windows Forms (`MainForm`, `ContactEditorForm`) | Display information, capture user input and present messages. |
| Business logic | `ContactManager` | Apply validation, duplicate checks and add/edit/delete/search rules. |
| Data access | `ContactRepository` | Read and write JSON contact data. |
| Data store | `contacts.json` | Store contact records locally. |

Each record contains a GUID identifier, full name, phone number, email address, address and notes. The repository serialises a list of `Contact` objects to JSON in the current Windows user's Local Application Data folder under `DigitalContactBook\contacts.json`. No remote database is used.

The design uses encapsulation and composition: `MainForm` uses `ContactManager`, and `ContactManager` uses `ContactRepository`. This separation supports modularity and maintainability.

### Interface specification

- **Main screen:** application title, search field, Add Contact, Edit Selected, Delete Selected and Clear Search buttons, contact table and record count.
- **Contact editor:** Full Name and Phone Number (required); Email, Address and Notes (optional); Save and Cancel buttons.
- **Search:** filters the displayed list by name, phone number or email as the user types.
- **Delete:** displays a confirmation prompt before removal.

## Project Structure

The companion C# project is organised into separate folders:

| File | Purpose |
| --- | --- |
| `DigitalContactBook.csproj` | .NET 8 Windows Forms project file |
| `Program.cs` | Application entry point |
| `Models/Contact.cs` | Contact data model and unique identifier |
| `BusinessLogic/ContactManager.cs` | Contact operations, validation and duplicate phone checking |
| `DataAccess/ContactRepository.cs` | JSON loading and saving |
| `Forms/MainForm.cs` | Main application window and contact grid |
| `Forms/ContactEditorForm.cs` | Add/edit contact dialog |
| `README.md` | Project documentation |

## Getting Started

1. Install Windows 11, Visual Studio 2022 and the **.NET desktop development** workload (.NET 8 SDK).
2. Open `DigitalContactBook.csproj` from the companion source project.
3. Restore packages if prompted, build the solution and run it.
4. The application creates/reads its JSON data in the current user's Local Application Data folder (`DigitalContactBook\contacts.json`).

The complete source files are supplied as a separate code archive because a Word report is not a suitable format for compiling and running a C# application.

## User Workflow

On startup, `ContactManager` loads saved contacts through `ContactRepository` and the main form displays them. The user can add a contact through the editor dialog, search by entering a term, edit a selected row or delete a selected row after confirmation. Changes are saved to JSON immediately after every successful add, edit or delete operation.

## Verification and Testing

The table below is the test plan. Actual outputs and pass/fail results must be recorded by the group after running the application — a test must not be marked as passed unless the observed result matches the expected result.

| ID | Level | Test / input | Expected result | Actual result | Status |
| --- | --- | --- | --- | --- | --- |
| TC01 | Unit/System | Add contact with valid name and phone | Contact is saved and displayed | To be recorded | Pending |
| TC02 | Unit/System | Save with empty name | Validation message; record not saved | To be recorded | Pending |
| TC03 | Unit/System | Save with empty phone | Validation message; record not saved | To be recorded | Pending |
| TC04 | Unit/System | Phone with fewer than 7 or more than 15 digits | Phone validation rejects input | To be recorded | Pending |
| TC05 | Unit/System | Enter malformed email | Email validation rejects input | To be recorded | Pending |
| TC06 | Integration | Add a contact then restart the application | Saved record is loaded from JSON | To be recorded | Pending |
| TC07 | System | Search using part of a name | Matching record(s) appear | To be recorded | Pending |
| TC08 | System | Search using phone digits | Matching record appears | To be recorded | Pending |
| TC09 | Integration | Edit an existing contact | Updated fields are saved and displayed | To be recorded | Pending |
| TC10 | System | Delete a contact and confirm | Record is removed | To be recorded | Pending |
| TC11 | System | Delete a contact and cancel | Record remains | To be recorded | Pending |
| TC12 | Acceptance | Use Add, Search, Edit and Delete from the GUI | User can complete the core workflow | To be recorded | Pending |

**Testing stages:** unit tests cover validation and contact-management methods; integration tests confirm `ContactManager` and `ContactRepository` work together and that the form calls the manager correctly; system tests execute end-to-end operations in the running application; acceptance tests ask representative users to complete common tasks and record feedback.

## Team Responsibilities and Schedule

| Member | Lead role | Detailed responsibilities | Evidence of contribution |
| --- | --- | --- | --- |
| Harmonie | Project Manager, Requirements Analyst, Report Coordinator | Coordinate meetings and schedule; define scope and feasibility; prepare functional/non-functional requirements and use-case scenarios; maintain risk register; compile and proofread report; coordinate submission checklist. | Planning section, feasibility, SRS, meeting notes, report integration and commits. |
| Victor | System Modeller, UI/UX Designer | Prepare use-case, class, sequence, activity and architecture models; plan screen layout; build or lead the Windows Forms presentation layer; check controls and workflows against the SRS. | UML/design artefacts, interface screens, UI commits and screenshots. |
| Chianugo | C# Developer, Data/Persistence, Testing Lead | Implement `Contact`, `ContactManager` and `ContactRepository`; implement JSON storage and validation; integrate modules; execute test cases; record actual results and defects; support build and demo. | C# modules, integration commits, test log, defect fixes and demonstration support. |

All three members review the requirements, understand the code, participate in integration and final testing, contribute to GitHub, rehearse the demonstration and are able to explain the project.

### Proposed schedule

| Period | Tasks | Lead members |
| --- | --- | --- |
| Week 1 | Planning, feasibility, requirements and initial UML models | Harmonie; Victor supports modelling |
| Week 2 | Complete diagrams, design interface, implement core classes and storage | Victor; Chianugo; Harmonie reviews requirements |
| Week 3 | Integrate, test, correct defects, capture screenshots, record demo and finalise report | All members |

### GitHub collaboration

Use a repository named `Digital-Contact-Book-CSharp` with all three members added as collaborators. Use descriptive commits and, where practical, separate branches for interface, business logic and documentation; merge reviewed work into the main branch. Insert the final repository URL in the report once available — no URL is invented here.

## Known Limitations and Future Work

- The initial release is for one local user; no sign-in or role-based access is provided.
- The JSON file is not encrypted; users should protect access to their Windows account and back up the file.
- Contacts are not synchronised across devices.
- Possible enhancements: contact photos, groups/categories, CSV import/export, sorting, backup/restore and optional database storage.

## Submission Checklist

- One complete PDF report containing the project lifecycle documentation.
- C# source project that builds and runs without errors on the target Windows environment.
- UML diagrams: Use Case, Class, Sequence, Activity and System Architecture.
- Testing log with actual outputs and pass/fail results.
- GitHub repository URL with source code and individual commit history.
- Short video demonstration showing the main features and validation cases.
- Screenshots of the running application.
- Full group member names and matriculation numbers.

## Conclusion

The Digital Contact Book is a manageable C# Software Engineering project demonstrating requirements engineering, system modelling, layered architecture, object-oriented programming, data persistence and software testing. A Windows Forms GUI provides a direct, accessible way to demonstrate contact-management operations, with clear lead responsibilities for all three members and joint accountability for the complete application and final submission.

## License

Distributed under the MIT License. See [LICENSE](LICENSE) for details.
