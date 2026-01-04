using TicketService.Models;

namespace TicketService.Services
{
    public interface ITicketService
    {
        // Типы билетов
        Task<TicketType> CreateTicketTypeAsync(Guid eventId, string name, string? description,
            decimal price, int quantity, int maxPerOrder, Guid organizerId);
        Task<List<TicketType>> GetTicketTypesByEventAsync(Guid eventId);

        // Корзина и заказы
        Task<Order> AddToCartAsync(Guid userId, Guid ticketTypeId, int quantity);
        Task<Order> GetCartAsync(Guid userId);
        Task<Order> CheckoutAsync(Guid userId, string email, string? phone);
        Task<List<Order>> GetUserOrdersAsync(Guid userId);

        // Билеты
        Task<List<Ticket>> GetUserTicketsAsync(Guid userId);
        Task<bool> ValidateTicketAsync(string ticketCode);

        // Интеграция с Event Service (для обратной совместимости)
        Task<bool> UpdateEventTicketInfoAsync(Guid eventId);
    }
}