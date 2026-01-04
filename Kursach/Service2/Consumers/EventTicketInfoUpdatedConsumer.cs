using Contracts.Events;
using EventService.Models;
using EventService.Services;
using MassTransit;

namespace EventService.Consumers
{
    public class EventTicketInfoUpdatedConsumer : IConsumer<EventTicketInfoUpdatedEvent>
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventTicketInfoUpdatedConsumer> _logger;

        public EventTicketInfoUpdatedConsumer(
            IEventService eventService,
            ILogger<EventTicketInfoUpdatedConsumer> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<EventTicketInfoUpdatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("📥 Received EventTicketInfoUpdatedEvent for event {EventId}",
                message.EventId);

            var request = new UpdateEventTicketInfoRequest
            {
                TicketsAvailable = message.TicketsAvailable,
                MinTicketPrice = message.MinTicketPrice,
                MaxTicketPrice = message.MaxTicketPrice,
                TotalTickets = message.TotalTickets,
                AvailableTickets = message.AvailableTickets
            };

            var success = await _eventService.UpdateTicketInfoAsync(message.EventId, request);

            if (success)
            {
                _logger.LogInformation(" Event ticket info updated for event {EventId}",
                    message.EventId);
            }
            else
            {
                _logger.LogWarning(" Failed to update ticket info for event {EventId}",
                    message.EventId);
            }
        }
    }

    public class TicketTypeCreatedConsumer : IConsumer<TicketTypeCreatedEvent>
    {
        private readonly ILogger<TicketTypeCreatedConsumer> _logger;

        public TicketTypeCreatedConsumer(ILogger<TicketTypeCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TicketTypeCreatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation(" Ticket type created: {TicketTypeName} for event {EventId} by organizer {OrganizerId}",
                message.Name, message.EventId, message.OrganizerId);

        }
    }
    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;

        public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("💰 Order created: {OrderId} by user {UserId} for {Amount}",
                message.OrderId, message.UserId, message.TotalAmount);

            // Можно добавить логику:
            // 1. Обновить статистику мероприятия
            // 2. Отправить уведомление организатору
            // 3. Записать в лог для аудита
        }
    }

    public class TicketPurchaseEmailConsumer : IConsumer<TicketPurchaseEmailEvent>
    {
        private readonly ILogger<TicketPurchaseEmailConsumer> _logger;

        public TicketPurchaseEmailConsumer(ILogger<TicketPurchaseEmailConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TicketPurchaseEmailEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("📧 Ticket purchase email requested for order {OrderId} to {Email}",
                message.OrderId, message.UserEmail);

            // В реальном приложении здесь была бы отправка email
            // Для демо просто логируем

            foreach (var ticket in message.Tickets)
            {
                _logger.LogInformation("🎟️ Ticket generated: {Code} for {Event}",
                    ticket.TicketCode, ticket.EventTitle);
            }
        }
    }
}
