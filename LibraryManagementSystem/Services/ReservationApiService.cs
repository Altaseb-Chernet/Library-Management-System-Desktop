using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class ReservationApiService(LibraryApiClient api)
{
    public List<Reservation> GetAll() => api.GetOrDefault<List<Reservation>>("api/reservations") ?? new();

    public Result Cancel(int reservationId) =>
        api.Send(HttpMethod.Post, $"api/reservations/{reservationId}/cancel");
}
