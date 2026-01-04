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
    public class TicketTypesController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly ILogger<TicketTypesController> _logger;

        public TicketTypesController(
            ITicketService ticketService,
            ILogger<TicketTypesController> logger)
        {
            _ticketService = ticketService;
            _logger = logger;
        }

        // GET: api/tickettypes/event/{eventId}
        [HttpGet("event/{eventId}")]
        [AllowAnonymous]
        public async Task<ActionResult<List<TicketType>>> GetTicketTypes(Guid eventId)
        {
            try
            {
                var ticketTypes = await _ticketService.GetTicketTypesByEventAsync(eventId);
                return Ok(ticketTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ticket types");
                return BadRequest(ex.Message);
            }
        }

        // POST: api/tickettypes
        [HttpPost]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult<TicketType>> CreateTicketType(
            [FromBody] CreateTicketTypeRequest request)
        {
            try
            {
                var organizerId = GetCurrentUserId();

                var ticketType = await _ticketService.CreateTicketTypeAsync(
                    request.EventId,
                    request.Name,
                    request.Description,
                    request.Price,
                    request.QuantityTotal,
                    request.MaxPerOrder,
                    organizerId);

                return CreatedAtAction(nameof(GetTicketTypes),
                    new { eventId = ticketType.EventId },
                    ticketType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ticket type");
                return BadRequest(ex.Message);
            }
        }

        // Request DTO прямо здесь (для упрощения)
        public class CreateTicketTypeRequest
        {
            public Guid EventId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public decimal Price { get; set; }
            public int QuantityTotal { get; set; }
            public int MaxPerOrder { get; set; } = 10;
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (Guid.TryParse(userIdClaim, out Guid userId))
                return userId;

            throw new UnauthorizedAccessException("Invalid user ID");
        }
        [HttpPost("{eventId}/update-event-info")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> UpdateEventInfo(Guid eventId)
        {
            try
            {
                var success = await _ticketService.UpdateEventTicketInfoAsync(eventId);
                return success ? Ok("Event info updated") : BadRequest("Failed to update");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
