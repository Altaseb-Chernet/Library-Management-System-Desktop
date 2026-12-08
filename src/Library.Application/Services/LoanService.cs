using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Interfaces.Infrastructure;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Services;

public class LoanService(
    ILoanRepository loans,
    IBookRepository books,
    IMemberRepository members,
    IReservationRepository reservations,
    ILibrarySettingRepository settingsRepo,
    IEmailNotificationService emailService,
    IUnitOfWork uow) : ILoanService
{
    public async Task<IReadOnlyList<LoanDto>> GetLoansAsync(string? filter, int? memberId = null, CancellationToken ct = default)
    {
        var settings = await settingsRepo.GetOrDefaultAsync(ct);
        var list = memberId.HasValue
            ? await loans.GetByMemberIdAsync(memberId.Value, ct)
            : await loans.GetAllWithDetailsAsync(ct);

        return list
            .Where(l => filter switch
            {
                "Active" => l.ReturnDate is null,
                "Overdue" => IsOverdue(l),
                "Returned" => l.ReturnDate is not null,
                _ => true
            })
            .Select(l => ToDto(l, settings.FinePerDay))
            .ToList();
    }

    public async Task<Result<LoanDto>> IssueAsync(IssueLoanRequest request, CancellationToken ct = default)
    {
        var settings = await settingsRepo.GetOrDefaultAsync(ct);
        var member = await members.GetByIdAsync(request.MemberId, ct);
        var book = await books.GetByIdAsync(request.BookId, ct);

        if (member is null) return new Result<LoanDto>(false, "Please select a member.");
        if (book is null) return new Result<LoanDto>(false, "Please select a book.");
        if (!member.IsActive) return new Result<LoanDto>(false, "This member account is inactive.");
        if (book.AvailableCopies <= 0) return new Result<LoanDto>(false, "No copies of this book are available.");

        var memberLoans = await loans.GetByMemberIdAsync(member.Id, ct);
        if (memberLoans.Count(l => l.ReturnDate is null) >= settings.MaxLoansPerMember)
            return new Result<LoanDto>(false, $"A member can borrow at most {settings.MaxLoansPerMember} books at a time.");

        if (memberLoans.Any(IsOverdue))
            return new Result<LoanDto>(false, "This member has overdue books. Return them first.");

        if (memberLoans.Any(l => l.Fine > 0 && !l.FinePaid))
            return new Result<LoanDto>(false, "This member has unpaid fines. Please collect them first.");

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            IssueDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(settings.LoanDays)
        };

        book.AvailableCopies--;
        await loans.AddAsync(loan, ct);
        books.Update(book);

        // Fulfill pending reservation if this member had one
        var nextRes = await reservations.GetNextPendingForBookAsync(book.Id, ct);
        if (nextRes is not null && nextRes.MemberId == member.Id)
        {
            nextRes.Status = ReservationStatus.Fulfilled;
            reservations.Update(nextRes);
        }

        await uow.SaveChangesAsync(ct);

        loan.Book = book;
        loan.Member = member;
        return new Result<LoanDto>(
            true,
            $"'{book.Title}' issued to {member.Name}. Due {loan.DueDate:dd MMM yyyy}.",
            ToDto(loan, settings.FinePerDay));
    }

    public async Task<Result<LoanDto>> ReturnAsync(int loanId, CancellationToken ct = default)
    {
        var settings = await settingsRepo.GetOrDefaultAsync(ct);
        var loan = await loans.GetByIdAsync(loanId, ct);
        if (loan is null) return new Result<LoanDto>(false, "Loan not found.");
        if (loan.ReturnDate is not null) return new Result<LoanDto>(false, "This book was already returned.");

        loan.ReturnDate = DateTime.Today;
        int daysLate = Math.Max(0, (DateTime.Today - loan.DueDate.Date).Days);
        loan.Fine = daysLate * settings.FinePerDay;
        loan.FinePaid = loan.Fine == 0;

        var book = await books.GetByIdAsync(loan.BookId, ct);
        if (book is not null)
        {
            book.AvailableCopies++;
            books.Update(book);

            var nextRes = await reservations.GetNextPendingForBookAsync(book.Id, ct);
            if (nextRes is not null && !string.IsNullOrWhiteSpace(nextRes.Member?.Email))
            {
                await emailService.SendAsync(
                    nextRes.Member.Email,
                    $"Reserved Book Available: {book.Title}",
                    $"Hello {nextRes.Member.Name}, '{book.Title}' is now available for pickup.",
                    ct);
            }
        }

        loans.Update(loan);
        await uow.SaveChangesAsync(ct);

        string msg = loan.Fine > 0
            ? $"Book returned {daysLate} day(s) late. Fine: {loan.Fine:N2} Birr."
            : "Book returned on time. No fine.";

        return new Result<LoanDto>(true, msg, ToDto(loan, settings.FinePerDay));
    }

    public async Task<Result<LoanDto>> RenewAsync(int loanId, CancellationToken ct = default)
    {
        var settings = await settingsRepo.GetOrDefaultAsync(ct);
        var loan = await loans.GetByIdAsync(loanId, ct);
        if (loan is null) return new Result<LoanDto>(false, "Loan not found.");
        if (loan.ReturnDate is not null) return new Result<LoanDto>(false, "Returned books cannot be renewed.");
        if (IsOverdue(loan)) return new Result<LoanDto>(false, "Overdue books cannot be renewed. Please return it.");
        if (loan.Renewals >= settings.MaxRenewals)
            return new Result<LoanDto>(false, "This loan was already renewed the maximum number of times.");

        loan.DueDate = loan.DueDate.AddDays(settings.LoanDays);
        loan.Renewals++;

        loans.Update(loan);
        await uow.SaveChangesAsync(ct);

        return new Result<LoanDto>(true, $"Loan renewed. New due date: {loan.DueDate:dd MMM yyyy}.", ToDto(loan, settings.FinePerDay));
    }

    public async Task<Result> PayFineAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await loans.GetByIdAsync(loanId, ct);
        if (loan is null) return new Result(false, "Loan not found.");
        if (loan.ReturnDate is null) return new Result(false, "Return the book first, then collect the fine.");
        if (loan.Fine <= 0 || loan.FinePaid) return new Result(false, "There is no unpaid fine on this loan.");

        loan.FinePaid = true;
        loans.Update(loan);
        await uow.SaveChangesAsync(ct);
        return new Result(true, $"Fine of {loan.Fine:N2} Birr marked as paid.");
    }

    private static bool IsOverdue(Loan l) => l.ReturnDate is null && l.DueDate.Date < DateTime.Today;

    private static LoanDto ToDto(Loan l, decimal finePerDay)
    {
        decimal fine = l.ReturnDate is not null
            ? l.Fine
            : IsOverdue(l) ? (DateTime.Today - l.DueDate.Date).Days * finePerDay : 0m;

        string status = l.ReturnDate is not null ? "Returned" : IsOverdue(l) ? "Overdue" : "Active";

        return new LoanDto(
            l.Id,
            l.BookId,
            l.Book?.Title ?? string.Empty,
            l.MemberId,
            l.Member?.Name ?? string.Empty,
            l.IssueDate,
            l.DueDate,
            l.ReturnDate,
            l.Renewals,
            fine,
            l.FinePaid,
            status);
    }
}
