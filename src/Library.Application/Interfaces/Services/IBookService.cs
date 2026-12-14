using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> SearchAsync(string? text, string? category, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default);
    Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<BookDto>> CreateAsync(CreateBookRequest request, CancellationToken ct = default);
    Task<Result<BookDto>> UpdateAsync(int id, UpdateBookRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
