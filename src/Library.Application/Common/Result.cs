namespace Library.Application.Common;

public record Result(bool Ok, string Message);

public record Result<T>(bool Ok, string Message, T? Data = default);
