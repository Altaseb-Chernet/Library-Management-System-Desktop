using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class BookService(
    IBookRepository books,
    ILoanRepository loans,
    IUnitOfWork uow) : IBookService
{
    public async Task<IReadOnlyList<BookDto>> SearchAsync(string? text, string? category, CancellationToken ct = default)
    {
        var list = await books.SearchAsync(text, category, ct);
        return list.Select(ToDto).ToList();
    }

    public Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default) =>
        books.GetCategoriesAsync(ct);

    public async Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var book = await books.GetByIdAsync(id, ct);
        return book is null ? null : ToDto(book);
    }

    public async Task<Result<BookDto>> CreateAsync(CreateBookRequest request, CancellationToken ct = default)
    {
        var isbn = request.Isbn.Trim();
        if (request.TotalCopies <= 0)
            return new Result<BookDto>(false, "Total copies must be greater than zero.");

        if (await books.GetByIsbnAsync(isbn, ct) is not null)
            return new Result<BookDto>(false, "A book with this ISBN already exists.");

        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Isbn = isbn,
            Category = request.Category.Trim(),
            TotalCopies = request.TotalCopies,
            AvailableCopies = request.TotalCopies
        };

        await books.AddAsync(book, ct);
        await uow.SaveChangesAsync(ct);
        return new Result<BookDto>(true, "Book added successfully.", ToDto(book));
    }

    public async Task<Result<BookDto>> UpdateAsync(int id, UpdateBookRequest request, CancellationToken ct = default)
    {
        var book = await books.GetByIdAsync(id, ct);
        if (book is null) return new Result<BookDto>(false, "Book not found.");

        var isbn = request.Isbn.Trim();
        var existingByIsbn = await books.GetByIsbnAsync(isbn, ct);
        if (existingByIsbn is not null && existingByIsbn.Id != id)
            return new Result<BookDto>(false, "Another book already uses this ISBN.");

        int onLoan = book.TotalCopies - book.AvailableCopies;
        if (request.TotalCopies < onLoan)
            return new Result<BookDto>(false, $"{onLoan} copies are currently on loan, so copies cannot be less than {onLoan}.");

        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Isbn = isbn;
        book.Category = request.Category.Trim();
        book.TotalCopies = request.TotalCopies;
        book.AvailableCopies = request.TotalCopies - onLoan;

        books.Update(book);
        await uow.SaveChangesAsync(ct);
        return new Result<BookDto>(true, "Book updated successfully.", ToDto(book));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var book = await books.GetByIdAsync(id, ct);
        if (book is null) return new Result(false, "Book not found.");

        if (await loans.HasActiveLoansForBookAsync(id, ct))
            return new Result(false, "This book has active loans and cannot be deleted.");

        books.Remove(book);
        await uow.SaveChangesAsync(ct);
        return new Result(true, "Book deleted.");
    }

    private static BookDto ToDto(Book b) =>
        new(b.Id, b.Title, b.Author, b.Isbn, b.Category, b.TotalCopies, b.AvailableCopies);
}
