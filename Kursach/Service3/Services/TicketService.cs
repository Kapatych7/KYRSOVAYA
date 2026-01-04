using Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System;
using TicketService.Models;

namespace TicketService.Services
{
    public class TicketService : ITicketService
    {
        private readonly TicketDbContext _context;
        private readonly ILogger<TicketService> _logger;
        private readonly IPublishEndpoint _publishEndpoint;

        public TicketService(
            TicketDbContext context,
            ILogger<TicketService> logger,
            IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _logger = logger;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<TicketType> CreateTicketTypeAsync(
            Guid eventId,
            string name,
            string? description,
            decimal price,
            int quantity,
            int maxPerOrder,
            Guid organizerId)
        {
            // Проверяем, существует ли мероприятие в Event Service
            // Теперь через событие, а не HTTP запрос
            var eventExists = await CheckEventExistsViaEventAsync(eventId);
            if (!eventExists)
            {
                throw new ArgumentException($"Event with id {eventId} does not exist");
            }

            var ticketType = new TicketType
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                Name = name,
                Description = description,
                Price = price,
                QuantityTotal = quantity,
                QuantityAvailable = quantity,
                MaxPerOrder = maxPerOrder,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TicketTypes.AddAsync(ticketType);
            await _context.SaveChangesAsync();

            // Отправляем событие вместо HTTP запроса
            await _publishEndpoint.Publish(new TicketTypeCreatedEvent
            {
                TicketTypeId = ticketType.Id,
                EventId = eventId,
                OrganizerId = organizerId,
                Name = name,
                Price = price,
                QuantityTotal = quantity,
                QuantityAvailable = quantity,
                CreatedAt = DateTime.UtcNow
            });

            // Также отправляем обновление информации о билетах
            await UpdateEventTicketInfoViaEventAsync(eventId);

            return ticketType;
        }

        public async Task<List<TicketType>> GetTicketTypesByEventAsync(Guid eventId)
        {
            return await _context.TicketTypes
                .Where(t => t.EventId == eventId && t.QuantityAvailable > 0)
                .ToListAsync();
        }

        public async Task<Order> AddToCartAsync(Guid userId, Guid ticketTypeId, int quantity)
        {
            _context.ChangeTracker.Clear();

            var ticketType = await _context.TicketTypes.FindAsync(ticketTypeId);
            if (ticketType == null)
                throw new ArgumentException("Ticket type not found");

            if (quantity > ticketType.MaxPerOrder)
                throw new ArgumentException($"Maximum {ticketType.MaxPerOrder} tickets per order");

            if (quantity > ticketType.QuantityAvailable)
                throw new ArgumentException($"Only {ticketType.QuantityAvailable} tickets available");

            var cart = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == "Pending");

            if (cart == null)
            {
                cart = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Status = "Pending",
                    TotalAmount = 0,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Orders.Add(cart);
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.TicketTypeId == ticketTypeId);

            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + quantity;
                if (newQuantity > ticketType.MaxPerOrder)
                    throw new ArgumentException($"Maximum {ticketType.MaxPerOrder} tickets per order");
                if (newQuantity > ticketType.QuantityAvailable)
                    throw new ArgumentException($"Only {ticketType.QuantityAvailable} tickets available");

                existingItem.Quantity = newQuantity;
                existingItem.UnitPrice = ticketType.Price;
            }
            else
            {
                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = cart.Id,
                    TicketTypeId = ticketTypeId,
                    Quantity = quantity,
                    UnitPrice = ticketType.Price
                };

                _context.OrderItems.Add(orderItem);

                if (cart.Items == null)
                    cart.Items = new List<OrderItem>();
                cart.Items.Add(orderItem);
            }

            cart.TotalAmount = cart.Items.Sum(i => i.Quantity * i.UnitPrice);
            await _context.SaveChangesAsync();

            await _publishEndpoint.Publish(new TicketsAddedToCartEvent
            {
                CartId = cart.Id,
                UserId = userId,
                TicketTypeId = ticketTypeId,
                Quantity = quantity,
                UnitPrice = ticketType.Price,
                Subtotal = quantity * ticketType.Price,
                AddedAt = DateTime.UtcNow
            });

            return cart;
        }

        public async Task<Order> GetCartAsync(Guid userId)
        {
            var cart = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == "Pending");

            return cart ?? new Order { UserId = userId, Status = "Pending", TotalAmount = 0 };
        }

        public async Task<Order> CheckoutAsync(Guid userId, string email, string? phone)
        {
            var cart = await GetCartAsync(userId);
            if (cart.Items.Count == 0)
                throw new InvalidOperationException("Cart is empty");

            // Проверяем доступность билетов
            foreach (var item in cart.Items)
            {
                var ticketType = await _context.TicketTypes.FindAsync(item.TicketTypeId);
                if (ticketType == null || ticketType.QuantityAvailable < item.Quantity)
                    throw new InvalidOperationException($"Not enough tickets available for {ticketType?.Name}");
            }

            // Резервируем билеты
            foreach (var item in cart.Items)
            {
                var ticketType = await _context.TicketTypes.FindAsync(item.TicketTypeId);
                ticketType!.QuantityAvailable -= item.Quantity;
            }

            // Обновляем статус заказа
            cart.Status = "Paid";
            cart.PaymentUrl = $"https://mock-payment.com/pay/{cart.Id}";

            var generatedTickets = new List<Ticket>();
            var eventId = Guid.Empty;

            // Генерируем билеты
            foreach (var item in cart.Items)
            {
                var ticketType = await _context.TicketTypes.FindAsync(item.TicketTypeId);
                eventId = ticketType!.EventId;

                for (int i = 0; i < item.Quantity; i++)
                {
                    var ticket = new Ticket
                    {
                        Id = Guid.NewGuid(),
                        OrderId = cart.Id,
                        TicketTypeId = item.TicketTypeId,
                        EventId = eventId,
                        UserId = userId,
                        TicketCode = GenerateTicketCode(),
                        Status = "Active",
                        CreatedAt = DateTime.UtcNow
                    };

                    generatedTickets.Add(ticket);
                    await _context.Tickets.AddAsync(ticket);
                }
            }

            await _context.SaveChangesAsync();

            // Отправляем событие о создании заказа
            await _publishEndpoint.Publish(new OrderCreatedEvent
            {
                OrderId = cart.Id,
                UserId = userId,
                TotalAmount = cart.TotalAmount,
                Items = cart.Items.Select(i => new OrderItemDto
                {
                    TicketTypeId = i.TicketTypeId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                CreatedAt = DateTime.UtcNow
            });

            // Отправляем событие о генерации билетов
            await _publishEndpoint.Publish(new OrderPaidEvent
            {
                OrderId = cart.Id,
                UserId = userId,
                TotalAmount = cart.TotalAmount,
                Tickets = generatedTickets.Select(t => new TicketGeneratedDto
                {
                    TicketId = t.Id,
                    TicketTypeId = t.TicketTypeId,
                    EventId = t.EventId,
                    TicketCode = t.TicketCode
                }).ToList(),
                PaidAt = DateTime.UtcNow
            });

            // Обновляем информацию о билетах через событие
            await UpdateEventTicketInfoViaEventAsync(eventId);

            return cart;
        }

        public async Task<List<Order>> GetUserOrdersAsync(Guid userId)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId && o.Status != "Pending")
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Ticket>> GetUserTicketsAsync(Guid userId)
        {
            return await _context.Tickets
                .Include(t => t.TicketType)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ValidateTicketAsync(string ticketCode)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.TicketCode == ticketCode);

            if (ticket == null || ticket.Status != "Active")
                return false;

            // Отмечаем билет как использованный
            ticket.Status = "Used";
            ticket.UsedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Отправляем событие
            await _publishEndpoint.Publish(new TicketUsedEvent
            {
                TicketId = ticket.Id,
                EventId = ticket.EventId,
                UserId = ticket.UserId,
                TicketCode = ticketCode,
                UsedAt = DateTime.UtcNow
            });

            return true;
        }

        public async Task<bool> UpdateEventTicketInfoAsync(Guid eventId)
        {
            // Старая версия через HTTP - оставляем для обратной совместимости
            return await UpdateEventTicketInfoViaEventAsync(eventId);
        }

        // Новый метод через события
        private async Task<bool> UpdateEventTicketInfoViaEventAsync(Guid eventId)
        {
            try
            {
                _logger.LogInformation(" Starting update for event {EventId}", eventId);

                var ticketTypes = await GetTicketTypesByEventAsync(eventId);
                _logger.LogInformation(" Found {Count} ticket types", ticketTypes.Count);

                if (ticketTypes.Count == 0)
                {
                    _logger.LogWarning(" No ticket types found for event {EventId}", eventId);
                    return false;
                }

                // Отправляем событие вместо HTTP запроса
                await _publishEndpoint.Publish(new EventTicketInfoUpdatedEvent
                {
                    EventId = eventId,
                    TicketsAvailable = ticketTypes.Any(t => t.QuantityAvailable > 0),
                    MinTicketPrice = ticketTypes.Min(t => t.Price),
                    MaxTicketPrice = ticketTypes.Max(t => t.Price),
                    TotalTickets = ticketTypes.Sum(t => t.QuantityTotal),
                    AvailableTickets = ticketTypes.Sum(t => t.QuantityAvailable),
                    UpdatedAt = DateTime.UtcNow
                });

                _logger.LogInformation(" Event ticket info update published for event {EventId}", eventId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Exception in UpdateEventTicketInfoViaEventAsync");
                return false;
            }
        }

        // Новый метод проверки существования мероприятия через события
        private async Task<bool> CheckEventExistsViaEventAsync(Guid eventId)
        {
            // Временное решение: запрос через HTTP
            // TODO: Реализовать через запрос-ответ в RabbitMQ
            try
            {
                // Создаем временный HTTP клиент
                using var httpClient = new HttpClient();
                httpClient.BaseAddress = new Uri("http://localhost:5125");

                var response = await httpClient.GetAsync($"/api/events/{eventId}/exists");
                return response.IsSuccessStatusCode &&
                       await response.Content.ReadFromJsonAsync<bool>();
            }
            catch
            {
                return false;
            }
        }

        private string GenerateTicketCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
        }
    }
}