# Architecture Diagram

This project is a C# Windows Forms desktop application. It uses an event-driven user interface and keeps all books, members, loans, and users in memory while the application is running.

## Application Architecture

<!-- mermaid-checked: no \n, no em-dash/en-dash, no {} in labels, subgraphs are id["label"], arrows are -->|"label"|, all subgraphs closed by end, ids unique -->
~~~mermaid
flowchart TD
    subgraph Startup["Startup"]
        Program["Program.cs"]
        Login["LoginForm"]
    end
    subgraph Presentation["Presentation Layer"]
        Main["MainForm"]
        Screens["Home Books Members Loans Reports"]
        Ui["Ui.cs and ChildForm"]
    end
    subgraph Business["Business Layer"]
        Service["LibraryService"]
        Rules["Loan and validation rules"]
    end
    subgraph ModelsLayer["Model Layer"]
        Models["Book Member Loan AppUser Result"]
    end
    subgraph Storage["Runtime Storage"]
        Memory[("In-memory lists")]
    end

    Program -->|"starts"| Login
    Login -->|"successful login"| Main
    Main -->|"shows and navigates"| Screens
    Screens -->|"uses shared helpers"| Ui
    Screens -->|"calls operations"| Service
    Service -->|"applies"| Rules
    Service -->|"creates and updates"| Models
    Service -->|"reads and writes"| Memory
    Service -.->|"DataChanged refresh event"| Screens
~~~

### Technology Stack Summary

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Runtime | .NET Windows Desktop | `net10.0-windows` | Runs the desktop application |
| UI | Windows Forms | .NET SDK | Forms, controls, menus, buttons, and events |
| Language | C# | Project default | Application implementation |
| Storage | `List<T>` collections | Runtime memory | Stores data only until the process closes |
| Architecture | Event-driven UI | Project pattern | User actions trigger event handlers and refresh events |

### Data Storage & External Services

There is no database, file storage, REST API, or external service in Phase 1. `LibraryService` owns static in-memory lists for books, members, loans, and users. Closing the application loses changes. The README describes a future Phase 2 in which the service methods can call a REST API while the forms remain mostly unchanged.

### Key Architectural Decisions

- Forms are separated from business logic: screens call `LibraryService` instead of directly changing lists.
- `LibraryService.DataChanged` broadcasts changes so open child screens refresh themselves.
- `MainForm` is the navigation shell; child forms are embedded inside its content panel.

## Component Relationships

<!-- mermaid-checked: no \n, no em-dash/en-dash, no {} in labels, subgraphs are id["label"], arrows are -->|"label"|, all subgraphs closed by end, ids unique -->
~~~mermaid
flowchart LR
    subgraph PresentationLayer["Presentation"]
        cLogin["LoginForm"]
        cMain["MainForm"]
        cHome["HomeForm"]
        cBooks["BooksForm"]
        cMembers["MembersForm"]
        cLoans["IssueReturnForm"]
        cReports["ReportsForm"]
    end
    subgraph BusinessLayer["Business Logic"]
        cService["LibraryService"]
    end
    subgraph ModelLayer["Models"]
        cModels["Book Member Loan User"]
        cResult["Result"]
    end
    subgraph SharedLayer["Shared UI"]
        cUi["Ui helpers"]
        cChild["ChildForm"]
    end

    cLogin -->|"login request"| cService
    cMain -->|"creates and hosts"| cHome
    cMain -->|"creates and hosts"| cBooks
    cMain -->|"creates and hosts"| cMembers
    cMain -->|"creates and hosts"| cLoans
    cMain -->|"creates and hosts"| cReports
    cHome -->|"dashboard queries"| cService
    cBooks -->|"book operations"| cService
    cMembers -->|"member operations"| cService
    cLoans -->|"loan operations"| cService
    cReports -->|"report queries"| cService
    cHome -.->|"inherits"| cChild
    cBooks -.->|"inherits"| cChild
    cMembers -.->|"inherits"| cChild
    cLoans -.->|"inherits"| cChild
    cReports -.->|"inherits"| cChild
    cChild -.->|"subscribes to"| cService
    cService -->|"returns"| cModels
    cService -->|"returns status"| cResult
    cHome -->|"uses"| cUi
    cBooks -->|"uses"| cUi
    cMembers -->|"uses"| cUi
    cLoans -->|"uses"| cUi
    cReports -->|"uses"| cUi
~~~

### Component Inventory

| Component | Layer | Type | Responsibility |
|---|---|---|---|
| `Program` | Startup | Entry point | Initializes the application and controls the login loop |
| `LoginForm` | Presentation | Form | Validates credentials and allows up to three failed attempts |
| `MainForm` | Presentation | Form shell | Provides menu, toolbar, status bar, navigation, logout, and exit |
| `HomeForm` | Presentation | Child form | Shows counts and quick navigation buttons |
| `BooksForm` | Presentation | Child form | Searches, adds, edits, and deletes books |
| `MembersForm` | Presentation | Child form | Searches, registers, edits, and deletes members |
| `IssueReturnForm` | Presentation | Child form | Issues, returns, renews books, and collects fines |
| `ReportsForm` | Presentation | Child form | Displays overdue loans, popular books, and unpaid fines |
| `LibraryService` | Business logic | Static service | Owns runtime data and enforces business rules |
| `Book`, `Member`, `Loan`, `AppUser` | Models | Data classes | Represent the main application data |
| `Result` | Models | Record | Carries success or failure status and a message |
| `Ui` | Shared UI | Helper class | Creates controls and common dialogs |
| `ChildForm` | Shared UI | Base form | Subscribes child screens to `DataChanged` and refreshes them |
