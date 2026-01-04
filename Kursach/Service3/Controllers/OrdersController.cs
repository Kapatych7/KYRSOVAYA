using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketService.Models;
using TicketService.Services;

namespace TicketService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ITicketService ticketService, ILogger<OrdersController> logger)
        {
            _ticketService = ticketService;
            _logger = logger;
        }

        // GET: api/orders
        [HttpGet]
        public async Task<ActionResult<List<Order>>> GetOrders()
        {
            try
            {
                var userId = GetCurrentUserId();
                var orders = await _ticketService.GetUserOrdersAsync(userId);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders");
                return BadRequest(ex.Message);
            }
        }

        // GET: api/orders/tickets
        [HttpGet("tickets")]
        public async Task<ActionResult<List<Ticket>>> GetTickets()
        {
            try
            {
                var userId = GetCurrentUserId();
                var tickets = await _ticketService.GetUserTicketsAsync(userId);
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tickets");
                return BadRequest(ex.Message);
            }
        }

        // GET: api/orders/validate/{ticketCode}
        [HttpGet("validate/{ticketCode}")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> ValidateTicket(string ticketCode)
        {
            try
            {
                var isValid = await _ticketService.ValidateTicketAsync(ticketCode);
                return Ok(isValid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating ticket");
                return BadRequest(ex.Message);
            }
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (Guid.TryParse(userIdClaim, out Guid userId))
                return userId;

            throw new UnauthorizedAccessException("Invalid user ID");
        }
    }
}
