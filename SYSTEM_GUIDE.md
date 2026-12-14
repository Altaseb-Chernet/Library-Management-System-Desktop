# Library Management System Guide

## 1. What Problem Does This System Solve?

Small and medium libraries often track books, members, loans, and fines in paper registers or loose spreadsheets, causing slow searches, forgotten overdue loans, and manual fine calculations.

This system replaces manual tracking with **one central SQL Server database** accessed through an **ASP.NET Core Web API (Onion Architecture)**:
- **Current Desktop Client (`LibraryManagementSystem/`)**: A responsive Windows Forms application for **Librarians** and **Administrators** at the front desk.
- **Future Web Client (Next.js)**: A planned browser portal for **Members** (to search, reserve, and view loans/fines) and **Administrators/Librarians** (to view dashboards, reports, and manage users) using the exact same REST API.

---

## 2. How the System Is Organized

### Backend (`src/` — 5-Layer Onion Architecture)
1. **`Library.Domain`**: Pure POCO entities (`Book`, `Member`, `Loan`, `Reservation`, `AppUser`, `LibrarySetting`), `BaseEntity`, and enums (`UserRole`, `ReservationStatus`). Zero external dependencies.
2. **`Library.Application`**: DTOs, `Result`/`Result<T>`, repository & external service interfaces, and business rules (`AuthService`, `BookService`, `MemberService`, `LoanService`, `ReservationService`, `ReportService`, `UserService`).
3. **`Library.Persistence`**: `LibraryDbContext` (EF Core + SQL Server), `DbSeeder` (auto-creates and seeds `LibraryManagementDb`), repositories, and `UnitOfWork`.
4. **`Library.Infrastructure`**: `PasswordHasher` (PBKDF2), `JwtTokenService` (JWT Bearer tokens), and `ConsoleEmailNotificationService`.
5. **`Library.API`**: REST Controllers (`Auth`, `Books`, `Members`, `Loans`, `Reservations`, `Reports`, `Users`), JWT authentication, CORS (`http://localhost:3000`), and Swagger UI.

### Desktop Application (`LibraryManagementSystem/`)
- **`Form1.cs`**: Startup launcher that runs the `LoginForm` → `MainForm` loop (re-opening `LoginForm` when the user signs out).
- **`Services/LibraryService.cs`**: `HttpClient` + JWT Bearer client that communicates with `Library.API`, caches synced data, and fires `DataChanged` and `StatusMessage` events so all open screens update automatically.
- **`Models/`**: Client-side models (`Book`, `Member`, `Loan`, `StaffMember`, `Reservation`, `SummaryReport`, `MostBorrowedBook`, `MonthlyLoanStat`, `LibrarySetting`, `Result`).
- **`Forms/`**: Programmatic, responsive WinForms screens styled via `Theme.cs`.

---

## 3. Login and Roles

`LoginForm` sends credentials to `POST /api/auth/login`. The API verifies the PBKDF2 password hash in SQL Server and returns a signed JWT token.

| Role | Username | Password | Allowed Client |
| :--- | :--- | :--- | :--- |
| Administrator | `admin` | `admin123` | Desktop & Future Web |
| Librarian | `librarian` | `lib123` | Desktop & Future Web |
| Member | `abebe` | `member123` | Future Web Portal only |

*(Desktop `LibraryService.Login` blocks `Member` accounts and directs them to the Web Portal.)*

### Librarian Responsibilities
- Manage books (add, update, delete, search, filter by category).
- Register, update, and delete members.
- Issue, return, renew loans, and collect overdue fines.
- View and cancel web reservations.
- View the Home KPI dashboard and Reports tabs.

### Administrator Responsibilities
- Everything a Librarian can do, plus:
- Access **Staff & Rules** (`StaffForm`) to create users, change roles/active status, and configure library policy settings (`LoanDays`, `MaxLoansPerMember`, `MaxRenewals`, `FinePerDay`).

---

## 4. MainForm Shell & Navigation

`MainForm` uses a modern sidebar layout:
- **Left Sidebar (`220px`)**: `Library Desk` brand, navigation buttons (`Home`, `Books`, `Members`, `Issue / Return`, `Reservations`, `Reports`, and `Staff & Rules` for Administrators), plus `Refresh` and `Sign Out` buttons.
- **Top Header (`56px`)**: Displays the current page title on the left and the logged-in user's name and role on the right.
- **Center Workspace (`contentHost`)**: Hosts the active child `Form` (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`).
- **Bottom Status Bar (`StatusStrip`)**: Shows real-time feedback messages from `LibraryService.StatusMessage`.

---

## 5. Desktop Screens Explained

### Home (`HomeForm`)
- **6 KPI Cards** in a responsive 3×2 grid: `Total Books`, `Total Members`, `Active Loans`, `Overdue Loans`, `Unpaid Fines (Birr)`, and `Pending Reservations`.
- **Overdue Loan Alerts**: Lists overdue loans with member, book, due date, days late, and fine.
- **Most Borrowed Books**: Ranks the most popular titles.

### Books (`BooksForm`)
- **Left (`62%`)**: Search by title, author, or ISBN + category dropdown + `Reset` + Books `DataGridView` (`Avail / Total` color-coded green/red).
- **Right (`38%`)**: Entry form (`Title`, `Author`, `ISBN`, `Category`, `Total Copies`) with `Add Book`, `Update`, `Delete`, and `Clear Form`. Input fields start empty on open and populate when clicking a row (`CellClick`).
- **Rules**: Unique ISBN; cannot reduce total copies below currently loaned copies; cannot delete books with active loans.

### Members (`MembersForm`)
- **Left (`62%`)**: Search by code (`M-001`), name, email, or phone; grid showing active loan counts and `Active`/`Inactive` status.
- **Right (`38%`)**: Form (`Full Name`, `Email`, `Phone`, `Active Member Account`) with `Register`, `Update`, `Delete`, and `Clear Form`. Starts empty on open.
- **Rules**: Unique email; cannot delete members with active loans or unpaid fines.

### Issue / Return (`IssueReturnForm`)
- **Smart Issue Card**: Dropdowns for active members and available books, plus a live eligibility hint that checks active loan limits, overdue books, unpaid fines, and pending web reservations before issuing.
- **Action Bar**: Status filter (`All`, `Active`, `Overdue`, `Returned`) + `Return Selected`, `Renew Selected`, and `Collect Fine`.
- **Loans Grid**: Color-coded status (`Overdue` red, `Active` blue, `Returned` green) and fine details.

### Reservations (`ReservationsForm`)
- Displays book reservations (ready for the future Next.js Member Portal), filterable by `All`, `Pending`, `Fulfilled`, and `Cancelled`, with a `Cancel Selected Reservation` action.

### Reports (`ReportsForm`)
- Summary banner + 4 tabs: `Overdue Loans`, `Most Borrowed Books`, `Unpaid Fines`, and `Monthly Loan Stats`.

### Staff & Rules (`StaffForm` — Administrator Only)
- **Left (`60%`)**: System users grid (`ID`, `Username`, `Full Name`, `Role`, `Status`).
- **Right (`40%`)**: Create/Update User (`Username`, `Full Name`, `Password`, `Role`, `Account Active`) and **Library Policy Settings** (`Loan Duration`, `Max Loans Per Member`, `Max Renewals`, `Overdue Fine Per Day`).

---

## 6. Future Next.js Web Application (Planned)

Because all business logic and SQL Server access live in `Library.API`, adding the **Next.js** web frontend requires no database changes:
1. **Member Portal**: Login/Register (`/api/auth/login`, `/api/auth/register`), Browse & Search Catalogue (`/api/books`), Reserve Unavailable Books (`/api/reservations`), View Own Loans & Fines (`/api/loans`).
2. **Admin & Librarian Web Portal**: Dashboard KPIs & Charts (`/api/reports/summary`, `/api/reports/monthly-loans`, `/api/reports/most-borrowed`), User & Policy Management (`/api/users`, `/api/users/settings`).
