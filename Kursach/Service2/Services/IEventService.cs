using EventService.Models;

namespace EventService.Services
{
    public interface IEventService
    {
        // Основные методы для мероприятий
        Task<EventResponse> CreateEventAsync(CreateEventRequest request, Guid organizerId);
        Task<EventResponse?> GetEventByIdAsync(Guid eventId);
        Task<List<EventResponse>> GetEventsAsync(
            string? category,
            DateTime? fromDate,
            DateTime? toDate,
            decimal? maxPrice,
            bool? hasTickets,
            string? search,
            int page = 1,
            int pageSize = 20);

        Task<bool> UpdateEventAsync(Guid eventId, UpdateEventRequest request, Guid organizerId);
        Task<bool> DeleteEventAsync(Guid eventId, Guid organizerId);
        Task<bool> PublishEventAsync(Guid eventId, Guid organizerId);
        Task<bool> CancelEventAsync(Guid eventId, Guid organizerId);

        // Методы организатора
        Task<List<EventResponse>> GetEventsByOrganizerAsync(Guid organizerId);

        // Метод для обновления информации о билетах (вызывается из Ticket Service)
        Task<bool> UpdateTicketInfoAsync(Guid eventId, UpdateEventTicketInfoRequest request);

        // Вспомогательные методы
        Task<bool> EventExistsAsync(Guid eventId);
        Task<bool> IsEventOrganizerAsync(Guid eventId, Guid organizerId);
    }
}
