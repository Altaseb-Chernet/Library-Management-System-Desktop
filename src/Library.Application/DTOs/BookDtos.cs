namespace Library.Application.DTOs;

public record BookDto(
    int Id,
    string Title,
    string Author,
    string Isbn,
    string Category,
    int TotalCopies,
    int AvailableCopies);

public record CreateBookRequest(string Title, string Author, string Isbn, string Category, int TotalCopies);

public record UpdateBookRequest(string Title, string Author, string Isbn, string Category, int TotalCopies);
