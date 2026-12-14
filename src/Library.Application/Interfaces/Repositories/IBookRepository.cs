using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> SearchAsync(string? text, string? category, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task AddAsync(Book book, CancellationToken ct = default);
    void Update(Book book);
    void Remove(Book book);
}
