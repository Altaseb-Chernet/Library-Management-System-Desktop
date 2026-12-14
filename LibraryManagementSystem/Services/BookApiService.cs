using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class BookApiService(LibraryApiClient api)
{
    public List<Book> GetAll() => api.GetOrDefault<List<Book>>("api/books") ?? new();

    public Result Add(string title, string author, string isbn, string category, int totalCopies) =>
        api.Send(HttpMethod.Post, "api/books", new { title, author, isbn, category, totalCopies });

    public Result Update(int id, string title, string author, string isbn, string category, int totalCopies) =>
        api.Send(HttpMethod.Put, $"api/books/{id}", new { title, author, isbn, category, totalCopies });

    public Result Delete(int id) =>
        api.Send(HttpMethod.Delete, $"api/books/{id}");
}
