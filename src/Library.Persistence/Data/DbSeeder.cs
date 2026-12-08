using Library.Application.Interfaces.Infrastructure;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(LibraryDbContext db, IPasswordHasher hasher, CancellationToken ct = default)
    {
        await db.Database.EnsureCreatedAsync(ct);

        if (!await db.Settings.AnyAsync(ct))
        {
            db.Settings.Add(new LibrarySetting
            {
                LoanDays = 14,
                MaxLoansPerMember = 3,
                MaxRenewals = 1,
                FinePerDay = 2m
            });
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Users.AnyAsync(ct))
        {
            var admin = new AppUser
            {
                Username = "admin",
                PasswordHash = hasher.Hash("admin123"),
                FullName = "System Administrator",
                Role = UserRole.Administrator,
                IsActive = true
            };
            var librarian = new AppUser
            {
                Username = "librarian",
                PasswordHash = hasher.Hash("lib123"),
                FullName = "Front Desk Librarian",
                Role = UserRole.Librarian,
                IsActive = true
            };
            var memberUser = new AppUser
            {
                Username = "abebe",
                PasswordHash = hasher.Hash("member123"),
                FullName = "Abebe Kebede",
                Role = UserRole.Member,
                IsActive = true
            };

            db.Users.AddRange(admin, librarian, memberUser);
            await db.SaveChangesAsync(ct);

            var books = new List<Book>
            {
                new() { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", Isbn = "9780262046305", Category = "Computer Science", TotalCopies = 3, AvailableCopies = 2 },
                new() { Title = "Clean Code", Author = "Robert C. Martin", Isbn = "9780132350884", Category = "Computer Science", TotalCopies = 2, AvailableCopies = 2 },
                new() { Title = "C# in Depth", Author = "Jon Skeet", Isbn = "9781617294532", Category = "Computer Science", TotalCopies = 2, AvailableCopies = 2 },
                new() { Title = "Database System Concepts", Author = "Abraham Silberschatz", Isbn = "9780078022159", Category = "Computer Science", TotalCopies = 2, AvailableCopies = 2 },
                new() { Title = "Things Fall Apart", Author = "Chinua Achebe", Isbn = "9780385474542", Category = "Literature", TotalCopies = 4, AvailableCopies = 3 },
                new() { Title = "Fiker Eskemekabir", Author = "Haddis Alemayehu", Isbn = "9789994453019", Category = "Literature", TotalCopies = 2, AvailableCopies = 2 },
                new() { Title = "A Brief History of Time", Author = "Stephen Hawking", Isbn = "9780553380163", Category = "Science", TotalCopies = 2, AvailableCopies = 2 },
                new() { Title = "Sapiens", Author = "Yuval Noah Harari", Isbn = "9780062316097", Category = "History", TotalCopies = 3, AvailableCopies = 3 }
            };
            db.Books.AddRange(books);
            await db.SaveChangesAsync(ct);

            var members = new List<Member>
            {
                new() { Name = "Abebe Kebede", Email = "abebe@example.com", Phone = "0911000001", JoinDate = DateTime.Today, IsActive = true, AppUserId = memberUser.Id },
                new() { Name = "Selam Tesfaye", Email = "selam@example.com", Phone = "0911000002", JoinDate = DateTime.Today, IsActive = true },
                new() { Name = "Daniel Mulugeta", Email = "daniel@example.com", Phone = "0911000003", JoinDate = DateTime.Today, IsActive = true },
                new() { Name = "Hana Bekele", Email = "hana@example.com", Phone = "0911000004", JoinDate = DateTime.Today, IsActive = true }
            };
            db.Members.AddRange(members);
            await db.SaveChangesAsync(ct);

            var today = DateTime.Today;
            db.Loans.AddRange(
                new Loan
                {
                    MemberId = members[0].Id,
                    BookId = books[0].Id,
                    IssueDate = today.AddDays(-3),
                    DueDate = today.AddDays(11)
                },
                new Loan
                {
                    MemberId = members[1].Id,
                    BookId = books[4].Id,
                    IssueDate = today.AddDays(-20),
                    DueDate = today.AddDays(-6) // Overdue
                },
                new Loan
                {
                    MemberId = members[2].Id,
                    BookId = books[1].Id,
                    IssueDate = today.AddDays(-40),
                    DueDate = today.AddDays(-26),
                    ReturnDate = today.AddDays(-10),
                    Fine = 32m,
                    FinePaid = false
                });
            await db.SaveChangesAsync(ct);
        }
    }
}
