using AuthService.Models;
using Contracts.Events;
using MassTransit;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Consumers
{
    public class UserRegisteredConsumer : IConsumer<UserRegisteredEvent>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UserRegisteredConsumer> _logger;

        public UserRegisteredConsumer(
            UserManager<ApplicationUser> userManager,
            ILogger<UserRegisteredConsumer> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("👤 User registered: {Email} with role {Role}",
                message.Email, message.Role);

            // Можно добавить:
            // 1. Отправить welcome email
            // 2. Создать профиль пользователя
            // 3. Обновить статистику
        }
    }

    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderCreatedConsumer(
            ILogger<OrderCreatedConsumer> logger,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _userManager = userManager;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var message = context.Message;

            var user = await _userManager.FindByIdAsync(message.UserId.ToString());
            if (user != null)
            {
                _logger.LogInformation("🛒 Order {OrderId} created by user {Email}",
                    message.OrderId, user.Email);
            }

        }
    }

    public class TicketUsedConsumer : IConsumer<TicketUsedEvent>
    {
        private readonly ILogger<TicketUsedConsumer> _logger;

        public TicketUsedConsumer(ILogger<TicketUsedConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TicketUsedEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation("🎟️ Ticket {TicketCode} used by user {UserId} for event {EventId}",
                message.TicketCode, message.UserId, message.EventId);

            // Можно:
            // 1. Отметить активность пользователя
            // 2. Обновить статистику посещений
        }
    }
}
