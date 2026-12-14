using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class MemberApiService(LibraryApiClient api)
{
    public List<Member> GetAll() => api.GetOrDefault<List<Member>>("api/members") ?? new();

    public Result Add(string name, string email, string phone) =>
        api.Send(HttpMethod.Post, "api/members", new { name, email, phone });

    public Result Update(int id, string name, string email, string phone, bool isActive) =>
        api.Send(HttpMethod.Put, $"api/members/{id}", new { name, email, phone, isActive });

    public Result Delete(int id) =>
        api.Send(HttpMethod.Delete, $"api/members/{id}");
}
