using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketService.Models;
using TicketService.Services;

namespace TicketService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly ILogger<CartController> _logger;

        public CartController(ITicketService ticketService, ILogger<CartController> logger)
        {
            _ticketService = ticketService;
            _logger = logger;
        }

        // GET: api/cart
        [HttpGet]
        public async Task<ActionResult<Order>> GetCart()
        {
            try
            {
                var userId = GetCurrentUserId();
                var cart = await _ticketService.GetCartAsync(userId);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart");
                return BadRequest(ex.Message);
            }
        }

        // POST: api/cart/add
        [HttpPost("add")]
        public async Task<ActionResult<Order>> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var cart = await _ticketService.AddToCartAsync(userId, request.TicketTypeId, request.Quantity);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding to cart");
                return BadRequest(ex.Message);
            }
        }

        // POST: api/cart/checkout
        [HttpPost("checkout")]
        public async Task<ActionResult<Order>> Checkout([FromBody] CheckoutRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var order = await _ticketService.CheckoutAsync(userId, request.Email, request.Phone);
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during checkout");
                return BadRequest(ex.Message);
            }
        }

        // Request DTOs
        public class AddToCartRequest
        {
            public Guid TicketTypeId { get; set; }
            public int Quantity { get; set; } = 1;
        }

        public class CheckoutRequest
        {
            public string Email { get; set; } = string.Empty;
            public string? Phone { get; set; }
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
