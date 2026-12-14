# Library Management System — Complete Technical & Presentation Guide

This document explains the **end-to-end architecture**, **database & API connection**, **Onion Architecture backend**, and **WinForms Desktop GUI & Dashboards** of the Library Management System (Group 11), so you can understand and present every part clearly.

---

## 1. High-Level System Architecture

The system has **three clients/layers** that share **one central SQL Server database**:

```mermaid
flowchart LR
    Desktop["WinForms Desktop App<br/>(Librarians & Admins)"] -->|HTTPS / HTTP + JWT| API["ASP.NET Core Web API<br/>(Library.API)"]
    Web["Next.js Web Portal<br/>(Members & Admins)"] -->|HTTPS / HTTP + JWT| API
    API --> App["Library.Application<br/>(Business Rules & Services)"]
    App --> Domain["Library.Domain<br/>(POCO Entities & Enums)"]
    App --> Persist["Library.Persistence<br/>(EF Core + Repositories)"]
    App --> Infra["Library.Infrastructure<br/>(JWT, PBKDF2 Hasher, Email)"]
    Persist --> DB[("SQL Server<br/>LibraryManagementDb")]
```

**Key Rule (from Project Specification):**
- Neither the Desktop App nor the Web App connects to SQL Server directly.
- **All data flows through `Library.API`** over REST + JSON, secured by **JWT Bearer tokens**.

---

## 2. End-to-End Application Flow (How Everything Works Together)

### A. Startup & Database Initialization (`src/Library.API/Program.cs`)
1. When `Library.API` starts, it registers:
   - `AddApplication()` — business services (`AuthService`, `BookService`, `MemberService`, `LoanService`, `ReservationService`, `ReportService`, `UserService`)
   - `AddPersistence(configuration)` — `LibraryDbContext` with SQL Server + Repositories + `UnitOfWork`
   - `AddInfrastructure(configuration)` — `PasswordHasher` (PBKDF2), `JwtTokenService`, `ConsoleEmailNotificationService`
   - JWT Bearer authentication + Authorization + CORS (`http://localhost:3000` for Next.js) + OpenAPI/Swagger UI
2. On startup, `DbSeeder.SeedAsync(db, hasher)` runs:
   - Calls `db.Database.EnsureCreatedAsync()` to create `LibraryManagementDb` in SQL Server if it does not exist.
   - Seeds default `LibrarySetting` (`LoanDays = 14`, `MaxLoansPerMember = 3`, `MaxRenewals = 1`, `FinePerDay = 2.00 Birr`).
   - Seeds 3 demo users (`admin` / `admin123`, `librarian` / `lib123`, `abebe` / `member123`), 8 books, 4 members, and 3 sample loans (1 active, 1 overdue, 1 returned with unpaid fine).

### B. Desktop Login & Token Flow
```mermaid
sequenceDiagram
    participant U as Staff User
    participant L as LoginForm
    participant S as LibraryService (Desktop)
    participant A as AuthController (/api/auth/login)
    participant DB as SQL Server

    U->>L: Enter username & password, click Sign In
    L->>S: Login(username, password)
    S->>A: POST /api/auth/login {username, password}
    A->>DB: Query Users + verify PBKDF2 hash
    DB-->>A: AppUser + Role
    A-->>S: 200 OK { ok: true, data: { token, username, fullName, role } }
    S->>S: Attach "Authorization: Bearer <token>" to HttpClient
    S->>A: SyncAll() -> GET books, members, loans, reservations, reports, settings
    S-->>L: Result(true, "Welcome...")
    L-->>U: Opens MainForm
```

### C. Event-Driven UI Refresh Flow (Desktop)
Every action in the Desktop app (adding a book, issuing a loan, returning a book, paying a fine, updating settings) follows this cycle:
1. User clicks a button in a Form (e.g., `Issue Book` in `IssueReturnForm`).
2. Form calls `libraryService.IssueLoan(memberId, bookId)`.
3. `LibraryService.Mutate(...)` sends `POST /api/loans/issue` with the JWT header.
4. `Library.API` runs `LoanService.IssueAsync(...)`, validates rules, updates SQL Server, and returns `Result<LoanDto>`.
5. On success, `LibraryService` calls `SyncAll()`, raises `StatusMessage?.Invoke(msg)` (updates the bottom status bar) and `DataChanged?.Invoke()`.
6. All open screens (`HomeForm`, `BooksForm`, `MembersForm`, `IssueReturnForm`, `ReportsForm`, `ReservationsForm`) listen to `DataChanged` and immediately refresh their KPI cards and grids.

---

## 3. The Connection Part (Database + Desktop-to-API)

### 3.1 API to SQL Server (`src/Library.Persistence`)
- **Connection String** in `src/Library.API/appsettings.json`:
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
  ```
- **Registration** in `src/Library.Persistence/DependencyInjection.cs`:
  ```csharp
  services.AddDbContext<LibraryDbContext>(options => options.UseSqlServer(connStr));
  ```
- **DbContext** in `src/Library.Persistence/Data/LibraryDbContext.cs`:
  - Maps 6 tables: `Books`, `Members`, `Loans`, `Reservations`, `Users`, `Settings`.
  - Enforces unique indexes on `Book.Isbn`, `Member.Email`, and `AppUser.Username`.
  - Ignores computed property `Member.Code` (`M-001` format) in EF Core mapping.
  - Uses `DeleteBehavior.Restrict` on `Loan -> Book` and `Loan -> Member` to protect loan history.

### 3.2 Desktop to Web API (`LibraryManagementSystem/Services/LibraryService.cs`)
- Uses a single `HttpClient` configured with `LIBRARY_API_URL` (defaults to `http://localhost:5087/`):
  ```csharp
  private readonly HttpClient http = new()
  {
      BaseAddress = new Uri(Environment.GetEnvironmentVariable("LIBRARY_API_URL") ?? "http://localhost:5087/"),
      Timeout = TimeSpan.FromSeconds(15)
  };
  ```
- After `Login()`, `http.DefaultRequestHeaders.Authorization` is set to `Bearer <JWT>`.
- Every `GET` uses `GetFromJsonAsync<T>(url, JsonOpts)` and every `POST`/`PUT`/`DELETE` uses `Mutate(method, url, payload)`.
- On `Logout()`, the `Authorization` header and all cached lists are cleared.

---

## 4. Onion Architecture Backend (`src/`)

| Layer | Project | Responsibility | Dependencies |
| :--- | :--- | :--- | :--- |
| **1. Domain** | `src/Library.Domain` | Pure POCO entities (`Book`, `Member`, `Loan`, `Reservation`, `AppUser`, `LibrarySetting`), `BaseEntity`, enums (`UserRole`, `ReservationStatus`) | **None** |
| **2. Application** | `src/Library.Application` | `Result` / `Result<T>`, DTOs, repository & external service interfaces, business logic (`AuthService`, `BookService`, `MemberService`, `LoanService`, `ReservationService`, `ReportService`, `UserService`) | `Library.Domain` |
| **3. Persistence** | `src/Library.Persistence` | `LibraryDbContext`, `DbSeeder`, EF Core SQL Server repositories (`BookRepository`, `MemberRepository`, `LoanRepository`, `ReservationRepository`, `UserRepository`, `LibrarySettingRepository`, `UnitOfWork`) | `Library.Application`, `Library.Domain` |
| **4. Infrastructure** | `src/Library.Infrastructure` | External & security implementations: `PasswordHasher` (PBKDF2-SHA256, 100k iterations), `JwtTokenService` (HMAC-SHA256, 12h expiry), `ConsoleEmailNotificationService` | `Library.Application`, `Library.Domain` |
| **5. API** | `src/Library.API` | REST Controllers, `[Authorize(Roles = ...)]`, JWT middleware, CORS, OpenAPI/Swagger | `Application`, `Persistence`, `Infrastructure` |

### API Endpoints Reference

| Controller | Route Prefix | Key Endpoints | Access |
| :--- | :--- | :--- | :--- |
| `AuthController` | `/api/auth` | `POST /login`, `POST /register` | Public (`[AllowAnonymous]`) |
| `BooksController` | `/api/books` | `GET /` (search/category), `GET /categories`, `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}` | `GET`: Public; Write: `Administrator, Librarian` |
| `MembersController` | `/api/members` | `GET /` (search), `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}` | `Administrator, Librarian` |
| `LoansController` | `/api/loans` | `GET /` (filter), `POST /issue`, `POST /{id}/return`, `POST /{id}/renew`, `POST /{id}/pay-fine` | `GET` & `renew`: Authenticated (`Member` sees own); Issue/Return/PayFine: Staff |
| `ReservationsController` | `/api/reservations` | `GET /`, `POST /`, `POST /{id}/cancel` | Authenticated (`Member` sees/cancels own) |
| `ReportsController` | `/api/reports` | `GET /summary`, `GET /most-borrowed`, `GET /monthly-loans` | `Administrator, Librarian` |
| `UsersController` | `/api/users` | `GET /`, `POST /`, `PUT /{id}`, `GET /settings`, `PUT /settings` | `GET /settings`: Staff; All others: `Administrator` |

---

## 5. Desktop GUI & Dashboard Code (`LibraryManagementSystem/`)

The WinForms project uses **programmatic responsive layouts** (`TableLayoutPanel`, `Dock`, `AutoScaleMode.Dpi`) instead of fixed-pixel `.Designer.cs` coordinates, preventing overlapping controls when resizing or maximizing.

### 5.1 Shared Design System (`Forms/Theme.cs`)
- **Color Palette**: Navy sidebar (`#162A45`), active blue (`#2563EB`), light surface (`#F4F6F9`), white cards with `1px` border (`#E2E8F0`), semantic colors (`Success` green, `Warning` amber, `Danger` red).
- **Reusable Builders**:
  - `Theme.MakeGrid()` — Double-buffered `DataGridView`, single-line headers (`WrapMode = False`), alternating row shading, full-row select, no row headers.
  - `Theme.MakeCard(title, out valueLabel, accentColor)` — KPI card with a `4px` left accent bar and `16pt` bold metric value.
  - `Theme.MakeCardContainer(heading, body)` — White bordered card with section heading.
  - `Theme.MakeButton(...)`, `Theme.MakeTextBox(...)`, `Theme.MakeFieldLabel(...)`.

### 5.2 Application Shell & Login
- **`Form1.cs`**: Entry loop that opens `LoginForm` as a modal dialog, then runs `MainForm`. If the user clicks **Sign Out** (`main.LoggedOut == true`), it loops back to `LoginForm`.
- **`LoginForm.cs`**: Centered `480x430` card with Username, Password, `Show password` toggle, inline validation/error label, and `Sign In` button. Rejects `Member` role accounts (members use the Web Portal).
- **`MainForm.cs`**:
  - **Left Sidebar (`220px`)**: `Library Desk` brand, navigation buttons (`Home`, `Books`, `Members`, `Issue / Return`, `Reservations`, `Reports`, and `Staff & Rules` shown only for `Administrator`), plus `Refresh` and `Sign Out` buttons at the bottom.
  - **Top Header (`56px`)**: Current page title on the left, logged-in user's full name & role badge on the right.
  - **Center Host (`contentHost`)**: Swaps child `Form`s (`TopLevel = false, Dock = Fill`) on navigation click.
  - **Bottom StatusStrip**: Displays live action feedback from `LibraryService.StatusMessage`.

### 5.3 Desktop Dashboards & Screens

1. **Dashboard Overview (`Forms/HomeForm.cs`)**
   - **Top Section (`226px`)**: A **3-column x 2-row** responsive `TableLayoutPanel` displaying 6 live KPI cards from `SummaryReport`:
     - `Total Books` | `Total Members` | `Active Loans`
     - `Overdue Loans` (turns red when `> 0`) | `Unpaid Fines (Birr)` | `Pending Reservations`
   - **Bottom Section (`55% / 45%` split)**:
     - **Overdue Loan Alerts**: Grid showing `Member`, `Book Title`, `Due`, `Late` (days), and `Fine`.
     - **Most Borrowed Books**: Grid showing `Book Title`, `Author`, and `Borrowed` count.

2. **Book Catalogue (`Forms/BooksForm.cs`)**
   - **Left (`62%`)**: Live search box (Title, Author, ISBN), Category filter dropdown, `Reset` button, and Books `DataGridView` (`Avail / Total` colored green when available, red when `0`).
   - **Right (`38%`)**: Entry form (`Title`, `Author`, `ISBN`, `Category`, `Total Copies`) with `Add Book`, `Update`, `Delete`, `Clear Form`. Uses `CellClick` so fields start empty on open.

3. **Library Members (`Forms/MembersForm.cs`)**
   - **Left (`62%`)**: Live search by member code (`M-001`), name, email, or phone; grid showing `Code`, `Full Name`, `Email`, `Phone`, `Active Loans`, `Status`.
   - **Right (`38%`)**: Form (`Full Name`, `Email`, `Phone`, `Active Member Account` checkbox) with `Register`, `Update`, `Delete`, `Clear Form`. Starts empty on open.

4. **Issue, Return, Renew & Fines (`Forms/IssueReturnForm.cs`)**
   - **Top Smart Issue Card**: Dropdowns for active members and available books + `Issue Book` button. Automatically evaluates and displays an eligibility hint before issuing (checks max loans, overdue books, unpaid fines, and pending web reservations).
   - **Middle Action Bar**: Status filter (`All`, `Active`, `Overdue`, `Returned`) + `Return Selected`, `Renew Selected`, `Collect Fine`.
   - **Bottom Grid**: All loan transactions with color-coded `Status` (`Overdue` red, `Active` blue, `Returned` green) and fine payment status.

5. **Web Reservations (`Forms/ReservationsForm.cs`)**
   - Status filter (`All`, `Pending`, `Fulfilled`, `Cancelled`), `Cancel Selected Reservation` button, and reservations grid synced with Web Portal activity.

6. **Reports & Analytics (`Forms/ReportsForm.cs`)**
   - Top summary banner + 4-tab `TabControl`:
     - `Overdue Loans`
     - `Most Borrowed Books`
     - `Unpaid Fines`
     - `Monthly Loan Stats`

7. **Staff & Policy Rules (`Forms/StaffForm.cs` — Administrator Only)**
   - **Left (`60%`)**: System users table (`ID`, `Username`, `Full Name`, `Role`, `Status`).
   - **Right (`40%`)**: Create/Update User (`Username`, `Full Name`, `Password`, `Role`, `Account Active`) + **Library Policy Settings** (`Loan Duration`, `Max Loans Per Member`, `Max Renewals`, `Overdue Fine Per Day`).

---

## 6. How to Run for Presentation / Demo

1. **Start the Web API (SQL Server)**
   ```powershell
   dotnet run --project src/Library.API/Library.API.csproj
   ```
   - API runs at `http://localhost:5087`
   - Swagger UI at `http://localhost:5087/swagger`

2. **Start the Windows Desktop App** (in a second terminal)
   ```powershell
   dotnet run --project LibraryManagementSystem/LibraryManagementSystem.csproj
   ```

3. **Demo Logins**
   - **Administrator** (all screens + Staff & Rules): `admin` / `admin123`
   - **Librarian** (daily operations): `librarian` / `lib123`
   - **Member** (for Next.js Web Portal): `abebe` / `member123`
