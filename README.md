# Library Management System

Full-stack **Library Management System** (Group 11) built with a **5-layer Onion Architecture** ASP.NET Core Web API backed by **SQL Server**, currently serving a **modern C# WinForms Desktop Application** (for librarians and administrators), and ready to serve a **future Next.js Web Portal** (for members, librarians, and administrators).

## Architecture (Onion Architecture)

All clients (Desktop today, and the planned Next.js Web App in the future) communicate exclusively through the REST API (`src/Library.API`). Neither client accesses SQL Server directly.

```text
LibraryManagementSystem/
├── src/
│   ├── Library.Domain/              # Core POCO entities, enums, BaseEntity (zero dependencies)
│   │   ├── Common/                  # BaseEntity
│   │   ├── Entities/                # Book, Member, Loan, Reservation, AppUser, LibrarySetting
│   │   └── Enums/                   # UserRole, ReservationStatus
│   │
│   ├── Library.Application/         # Business logic, DTOs, service & repository interfaces
│   │   ├── Common/                  # Result, Result<T>
│   │   ├── DTOs/                    # Auth, Book, Member, Loan, Reservation, Report, User DTOs
│   │   ├── Interfaces/              # Repositories, Infrastructure adapters, Application services
│   │   └── Services/                # AuthService, BookService, MemberService, LoanService, etc.
│   │
│   ├── Library.Persistence/         # Database layer (EF Core + SQL Server)
│   │   ├── Data/                    # LibraryDbContext, DbSeeder (auto-creates & seeds DB)
│   │   └── Repositories/            # Book, Member, Loan, Reservation, User, Setting, UnitOfWork
│   │
│   ├── Library.Infrastructure/      # External & cross-cutting services
│   │   ├── External/                # ConsoleEmailNotificationService (SMTP/SendGrid ready)
│   │   └── Security/                # JwtTokenService, PasswordHasher (PBKDF2)
│   │
│   └── Library.API/                 # ASP.NET Core Web API (Controllers, JWT, Swagger, CORS)
│       ├── Controllers/             # Auth, Books, Members, Loans, Reservations, Reports, Users
│       ├── appsettings.json         # SQL Server connection string & JwtSettings
│       └── Program.cs
│
├── LibraryManagementSystem/         # C# WinForms Desktop Application (Staff Portal)
│   ├── Forms/                       # Theme, LoginForm, MainForm, HomeForm, BooksForm, MembersForm,
│   │                                # IssueReturnForm, ReservationsForm, ReportsForm, StaffForm
│   ├── Models/                      # Book, Member, Loan, StaffMember, Reservation, Report & Setting models
│   ├── Services/                    # LibraryService (HttpClient + JWT -> Library.API)
│   ├── Form1.cs                     # Application login/main loop launcher
│   └── LibraryManagementSystem.csproj
│
├── Docs/                            # Project specification PDF & presentation guide
├── SYSTEM_GUIDE.md                  # Full system walkthrough (Desktop + API + Future Web)
├── UI_CONTROLS_GUIDE.md             # Desktop WinForms layout, Theme, and controls reference
└── LibraryManagementSystem.slnx     # Solution file
```

## Run the System

### 1. Start the Web API (SQL Server)
Ensure SQL Server / LocalDB is available (`DefaultConnection` in `src/Library.API/appsettings.json` uses `(localdb)\mssqllocaldb`). On first run, `DbSeeder` automatically creates `LibraryManagementDb` and seeds demo data.

```powershell
dotnet run --project src/Library.API/Library.API.csproj
```
- API base URL: `http://localhost:5087`
- OpenAPI / Swagger UI: `http://localhost:5087/swagger`

### 2. Start the Windows Desktop App
In a second terminal (while `Library.API` is running):

```powershell
dotnet run --project LibraryManagementSystem/LibraryManagementSystem.csproj
```
*(Optional: set `LIBRARY_API_URL` if the API runs on a different URL.)*

### Demo Accounts
| Role | Username | Password | Client |
| :--- | :--- | :--- | :--- |
| Administrator | `admin` | `admin123` | Desktop & Future Web |
| Librarian | `librarian` | `lib123` | Desktop & Future Web |
| Member | `abebe` | `member123` | Future Web Portal |

## Business Rules
- **Loan duration**: 14 days (configurable by Admin in `Staff & Rules`)
- **Max active loans per member**: 3
- **Max renewals**: 1 (cannot renew overdue or returned loans)
- **Overdue fine**: 2.00 Birr/day
- **Issue guards**: Cannot issue to inactive members, members with overdue loans, or members with unpaid fines.
- **Delete guards**: Cannot delete books with active loans or members with active loans / unpaid fines.

## Future Roadmap: Next.js Web Portal
The backend API (`src/Library.API`) is already prepared for the **Next.js / React** web application (CORS enabled for `http://localhost:3000`, JWT role-based endpoints, and `Reservation` + `Reports` endpoints ready):
- **Member Portal** (`/login`, `/register`, `/catalogue`, `/account`): Search/filter books, reserve unavailable books, view active loans, due dates, and fines.
- **Admin & Librarian Web Portal** (`/dashboard`, `/reports`, `/admin`): Monthly borrowing charts, overdue tables, user/role management, and library policy settings.
