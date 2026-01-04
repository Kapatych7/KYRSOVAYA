using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.Events
{
    // Событие: Создан новый тип билета
    public record TicketTypeCreatedEvent
    {
        public Guid TicketTypeId { get; init; }
        public Guid EventId { get; init; }
        public Guid OrganizerId { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int QuantityTotal { get; init; }
        public int QuantityAvailable { get; init; }
        public DateTime CreatedAt { get; init; }
    }

    // Событие: Билеты добавлены в корзину
    public record TicketsAddedToCartEvent
    {
        public Guid CartId { get; init; }
        public Guid UserId { get; init; }
        public Guid TicketTypeId { get; init; }
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
        public decimal Subtotal { get; init; }
        public DateTime AddedAt { get; init; }
    }

    // Событие: Заказ создан (оформление корзины)
    public record OrderCreatedEvent
    {
        public Guid OrderId { get; init; }
        public Guid UserId { get; init; }
        public decimal TotalAmount { get; init; }
        public List<OrderItemDto> Items { get; init; } = new();
        public DateTime CreatedAt { get; init; }
    }

    // Событие: Заказ оплачен
    public record OrderPaidEvent
    {
        public Guid OrderId { get; init; }
        public Guid UserId { get; init; }
        public decimal TotalAmount { get; init; }
        public List<TicketGeneratedDto> Tickets { get; init; } = new();
        public DateTime PaidAt { get; init; }
    }

    // Событие: Обновлена информация о билетах мероприятия
    public record EventTicketInfoUpdatedEvent
    {
        public Guid EventId { get; init; }
        public bool TicketsAvailable { get; init; }
        public decimal? MinTicketPrice { get; init; }
        public decimal? MaxTicketPrice { get; init; }
        public int? TotalTickets { get; init; }
        public int? AvailableTickets { get; init; }
        public DateTime UpdatedAt { get; init; }
    }

    // Событие: Билет использован (валидация)
    public record TicketUsedEvent
    {
        public Guid TicketId { get; init; }
        public Guid EventId { get; init; }
        public Guid UserId { get; init; }
        public string TicketCode { get; init; } = string.Empty;
        public DateTime UsedAt { get; init; }
    }

    // DTO для элементов заказа
    public record OrderItemDto
    {
        public Guid TicketTypeId { get; init; }
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
    }

    // DTO для сгенерированных билетов
    public record TicketGeneratedDto
    {
        public Guid TicketId { get; init; }
        public Guid TicketTypeId { get; init; }
        public Guid EventId { get; init; }
        public string TicketCode { get; init; } = string.Empty;
    }
}
