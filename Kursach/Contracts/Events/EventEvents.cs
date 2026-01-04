using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.Events
{
    // Событие: Создано новое мероприятие
    public record EventCreatedEvent
    {
        public Guid EventId { get; init; }
        public Guid OrganizerId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public DateTime DateTime { get; init; }
        public string Status { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
    }

    // Событие: Мероприятие опубликовано
    public record EventPublishedEvent
    {
        public Guid EventId { get; init; }
        public Guid OrganizerId { get; init; }
        public string Title { get; init; } = string.Empty;
        public DateTime DateTime { get; init; }
        public DateTime PublishedAt { get; init; }
    }

    // Событие: Мероприятие отменено
    public record EventCancelledEvent
    {
        public Guid EventId { get; init; }
        public Guid OrganizerId { get; init; }
        public string Reason { get; init; } = string.Empty;
        public DateTime CancelledAt { get; init; }
    }

    // Событие: Мероприятие обновлено
    public record EventUpdatedEvent
    {
        public Guid EventId { get; init; }
        public Guid OrganizerId { get; init; }
        public string Title { get; init; } = string.Empty;
        public DateTime UpdatedAt { get; init; }
    }
    // Событие: Отправить email с билетами
    public record TicketPurchaseEmailEvent
    {
        public Guid OrderId { get; init; }
        public Guid UserId { get; init; }
        public string UserEmail { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
        public decimal TotalAmount { get; init; }
        public List<TicketInfoDto> Tickets { get; init; } = new();
        public DateTime PurchasedAt { get; init; }
    }

    // Событие: Отправить email организатору
    public record EventTicketsSoldEvent
    {
        public Guid EventId { get; init; }
        public Guid OrganizerId { get; init; }
        public string OrganizerEmail { get; init; } = string.Empty;
        public int TicketsSold { get; init; }
        public decimal TotalRevenue { get; init; }
        public DateTime SoldAt { get; init; }
    }

    // Событие: Напоминание о мероприятии
    public record EventReminderEvent
    {
        public Guid EventId { get; init; }
        public string EventTitle { get; init; } = string.Empty;
        public DateTime EventDateTime { get; init; }
        public List<AttendeeDto> Attendees { get; init; } = new();
        public DateTime ReminderSentAt { get; init; }
    }

    public record TicketInfoDto
    {
        public string TicketCode { get; init; } = string.Empty;
        public string TicketTypeName { get; init; } = string.Empty;
        public string EventTitle { get; init; } = string.Empty;
        public DateTime EventDateTime { get; init; }
        public string VenueName { get; init; } = string.Empty;
        public string VenueAddress { get; init; } = string.Empty;
    }

    public record AttendeeDto
    {
        public Guid UserId { get; init; }
        public string Email { get; init; } = string.Empty;
        public int TicketCount { get; init; }
    }
    // Событие: Посещение страницы мероприятия
    public record EventViewedEvent
    {
        public Guid EventId { get; init; }
        public Guid? UserId { get; init; }
        public DateTime ViewedAt { get; init; }
        public string? UserAgent { get; init; }
        public string? IpAddress { get; init; }
    }

    // Событие: Добавление в корзину (для аналитики)
    public record CartActionEvent
    {
        public Guid? UserId { get; init; }
        public Guid TicketTypeId { get; init; }
        public string Action { get; init; } = string.Empty; // "add", "remove", "update"
        public int Quantity { get; init; }
        public DateTime ActionAt { get; init; }
    }

    // Событие: Конверсия (покупка после просмотра)
    public record ConversionEvent
    {
        public Guid UserId { get; init; }
        public Guid EventId { get; init; }
        public TimeSpan TimeToPurchase { get; init; }
        public decimal OrderAmount { get; init; }
        public DateTime ConvertedAt { get; init; }
    }

    // Событие: Популярность мероприятия
    public record EventPopularityEvent
    {
        public Guid EventId { get; init; }
        public string EventTitle { get; init; } = string.Empty;
        public int Views24h { get; init; }
        public int CartAdds24h { get; init; }
        public int Purchases24h { get; init; }
        public DateTime CalculatedAt { get; init; }
    }
    // Событие: Инвалидация кэша
    public record CacheInvalidationEvent
    {
        public string CacheKey { get; init; } = string.Empty;
        public string Pattern { get; init; } = string.Empty; // Для pattern invalidation
        public DateTime InvalidatedAt { get; init; }
    }

    // Событие: Обновление кэша мероприятия
    public record EventCacheUpdateEvent
    {
        public Guid EventId { get; init; }
        public string CacheKey { get; init; } = string.Empty;
        public object? Data { get; init; }
        public DateTime UpdatedAt { get; init; }
    }

    // Событие: Обновление кэша билетов
    public record TicketCacheUpdateEvent
    {
        public Guid EventId { get; init; }
        public List<TicketTypeCacheDto> TicketTypes { get; init; } = new();
        public DateTime UpdatedAt { get; init; }
    }

    public record TicketTypeCacheDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int QuantityAvailable { get; init; }
    }
    public record EventTicketInfoConfirmedEvent
    {
        public Guid EventId { get; init; }
        public DateTime UpdatedAt { get; init; }
        public DateTime ConfirmedAt { get; init; }
    }

}
