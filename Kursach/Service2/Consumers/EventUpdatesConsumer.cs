using Contracts.Events;
using EventService.Models;
using EventService.Services;
using MassTransit;

namespace EventService.Consumers
{
    public class EventCacheUpdateConsumer : IConsumer<EventCacheUpdateEvent>
    {
        private readonly ILogger<EventCacheUpdateConsumer> _logger;

        public EventCacheUpdateConsumer(ILogger<EventCacheUpdateConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<EventCacheUpdateEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("🧹 Cache update for event {EventId} with key {CacheKey}",
                message.EventId, message.CacheKey);

            // В реальном приложении здесь было бы обновление Redis кэша
            // Для демо просто логируем

            await Task.CompletedTask;
        }
    }

    public class EventPopularityConsumer : IConsumer<EventPopularityEvent>
    {
        private readonly ILogger<EventPopularityConsumer> _logger;
        private readonly EventDbContext _context;

        public EventPopularityConsumer(
            ILogger<EventPopularityConsumer> logger,
            EventDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task Consume(ConsumeContext<EventPopularityEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("📈 Event popularity: {EventTitle} - Views: {Views}, Adds: {Adds}, Purchases: {Purchases}",
                message.EventTitle, message.Views24h, message.CartAdds24h, message.Purchases24h);

            // Можно сохранять в БД для аналитики
            // Или обновлять рейтинг мероприятия
        }
    }
}