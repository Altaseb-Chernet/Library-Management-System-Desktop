using Library.Application.Interfaces.Repositories;
using Library.Domain.Entities;
using Library.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

public class BookRepository(LibraryDbContext db) : IBookRepository
{
    public Task<Book?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default) =>
        db.Books.FirstOrDefaultAsync(b => b.Isbn == isbn, ct);

    public async Task<IReadOnlyList<Book>> SearchAsync(string? text, string? category, CancellationToken ct = default)
    {
        var query = db.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(b => b.Category == category);

        if (!string.IsNullOrWhiteSpace(text))
        {
            var term = text.Trim();
            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                b.Isbn.Contains(term));
        }

        return await query.OrderBy(b => b.Title).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default) =>
        await db.Books.AsNoTracking()
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(ct);

    public Task<int> CountAsync(CancellationToken ct = default) => db.Books.CountAsync(ct);

    public async Task AddAsync(Book book, CancellationToken ct = default) => await db.Books.AddAsync(book, ct);
    public void Update(Book book) => db.Books.Update(book);
    public void Remove(Book book) => db.Books.Remove(book);
}
