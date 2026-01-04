using EventService.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace EventService.Services
{
    public class EventService : IEventService
    {
        private readonly EventDbContext _context;
        private readonly ILogger<EventService> _logger;

        public EventService(EventDbContext context, ILogger<EventService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<EventResponse> CreateEventAsync(CreateEventRequest request, Guid organizerId)
        {
            var newEvent = new Event
            {
                Id = Guid.NewGuid(),
                OrganizerId = organizerId,
                Title = request.Title,
                Description = request.Description,
                Category = request.Category,
                DateTime = request.DateTime.ToUniversalTime(),
                VenueName = request.VenueName,
                VenueAddress = request.VenueAddress,
                ImageUrl = request.ImageUrl,
                Status = "Draft",
                TicketsAvailable = false, // Пока нет билетов
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Events.AddAsync(newEvent);
            await _context.SaveChangesAsync();

            return MapToResponse(newEvent);
        }

        public async Task<EventResponse?> GetEventByIdAsync(Guid eventId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null)
                return null;

            return MapToResponse(eventItem);
        }

        public async Task<List<EventResponse>> GetEventsAsync(
            string? category,
            DateTime? fromDate,
            DateTime? toDate,
            decimal? maxPrice,
            bool? hasTickets,
            string? search,
            int page = 1,
            int pageSize = 20)
        {
            var query = _context.Events.AsQueryable();

            // Только опубликованные мероприятия
            query = query.Where(e => e.Status == "Published");

            // Фильтр по категории
            if (!string.IsNullOrEmpty(category))
                query = query.Where(e => e.Category == category);

            // Фильтр по дате
            if (fromDate.HasValue)
                query = query.Where(e => e.DateTime >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(e => e.DateTime <= toDate.Value);

            // Фильтр по цене (используем MinTicketPrice)
            if (maxPrice.HasValue)
                query = query.Where(e => e.MinTicketPrice <= maxPrice.Value || e.MinTicketPrice == null);

            // Фильтр по наличию билетов
            if (hasTickets.HasValue)
                query = query.Where(e => e.TicketsAvailable == hasTickets.Value);

            // Поиск по названию и месту
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(e =>
                    e.Title.ToLower().Contains(search) ||
                    e.VenueName.ToLower().Contains(search) ||
                    e.Description.ToLower().Contains(search));
            }

            // Пагинация
            query = query
                .OrderBy(e => e.DateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var events = await query.ToListAsync();
            return events.Select(MapToResponse).ToList();
        }

        public async Task<bool> UpdateEventAsync(Guid eventId, UpdateEventRequest request, Guid organizerId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null || eventItem.OrganizerId != organizerId)
                return false;

            // Обновляем только переданные поля
            if (!string.IsNullOrEmpty(request.Title))
                eventItem.Title = request.Title;

            if (!string.IsNullOrEmpty(request.Description))
                eventItem.Description = request.Description;

            if (!string.IsNullOrEmpty(request.Category))
                eventItem.Category = request.Category;

            if (request.DateTime.HasValue)
                eventItem.DateTime = request.DateTime.Value.ToUniversalTime();

            if (!string.IsNullOrEmpty(request.VenueName))
                eventItem.VenueName = request.VenueName;

            if (!string.IsNullOrEmpty(request.VenueAddress))
                eventItem.VenueAddress = request.VenueAddress;

            if (!string.IsNullOrEmpty(request.ImageUrl))
                eventItem.ImageUrl = request.ImageUrl;

            eventItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEventAsync(Guid eventId, Guid organizerId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null || eventItem.OrganizerId != organizerId)
                return false;

            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishEventAsync(Guid eventId, Guid organizerId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null || eventItem.OrganizerId != organizerId)
                return false;

            // Можно публиковать только черновики
            if (eventItem.Status != "Draft")
                return false;

            // Нельзя публиковать прошедшие мероприятия
            if (eventItem.DateTime < DateTime.UtcNow)
                return false;

            eventItem.Status = "Published";
            eventItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelEventAsync(Guid eventId, Guid organizerId)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null || eventItem.OrganizerId != organizerId)
                return false;

            // Можно отменять только опубликованные мероприятия
            if (eventItem.Status != "Published")
                return false;

            eventItem.Status = "Cancelled";
            eventItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<EventResponse>> GetEventsByOrganizerAsync(Guid organizerId)
        {
            var events = await _context.Events
                .Where(e => e.OrganizerId == organizerId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            return events.Select(MapToResponse).ToList();
        }

        // ВАЖНО: Этот метод вызывается из Ticket Service (через HTTP или RabbitMQ)
        public async Task<bool> UpdateTicketInfoAsync(Guid eventId, UpdateEventTicketInfoRequest request)
        {
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null)
                return false;

            eventItem.TicketsAvailable = request.TicketsAvailable;
            eventItem.MinTicketPrice = request.MinTicketPrice;
            eventItem.MaxTicketPrice = request.MaxTicketPrice;
            eventItem.TotalTickets = request.TotalTickets;
            eventItem.AvailableTickets = request.AvailableTickets;
            eventItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EventExistsAsync(Guid eventId)
        {
            return await _context.Events.AnyAsync(e => e.Id == eventId);
        }

        public async Task<bool> IsEventOrganizerAsync(Guid eventId, Guid organizerId)
        {
            return await _context.Events
                .AnyAsync(e => e.Id == eventId && e.OrganizerId == organizerId);
        }

        private EventResponse MapToResponse(Event eventItem)
        {
            return new EventResponse
            {
                Id = eventItem.Id,
                OrganizerId = eventItem.OrganizerId,
                Title = eventItem.Title,
                Description = eventItem.Description,
                Category = eventItem.Category,
                DateTime = eventItem.DateTime,
                VenueName = eventItem.VenueName,
                VenueAddress = eventItem.VenueAddress,
                ImageUrl = eventItem.ImageUrl,
                Status = eventItem.Status,
                TicketsAvailable = eventItem.TicketsAvailable,
                MinTicketPrice = eventItem.MinTicketPrice,
                MaxTicketPrice = eventItem.MaxTicketPrice,
                TotalTickets = eventItem.TotalTickets,
                AvailableTickets = eventItem.AvailableTickets,
                CreatedAt = eventItem.CreatedAt
            };
        }
    }
}
