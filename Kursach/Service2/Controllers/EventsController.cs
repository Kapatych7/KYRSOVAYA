using EventService.Models;
using EventService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventsController> _logger;

        public EventsController(IEventService eventService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        // GET: api/events (публичный поиск)
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<EventResponse>>> GetEvents(
            [FromQuery] string? category,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] decimal? maxPrice,
            [FromQuery] bool? hasTickets,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var events = await _eventService.GetEventsAsync(
                    category, fromDate, toDate, maxPrice, hasTickets, search, page, pageSize);

                return Ok(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting events");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/events/{id} (публичный доступ)
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<EventResponse>> GetEvent(Guid id)
        {
            try
            {
                var eventItem = await _eventService.GetEventByIdAsync(id);

                if (eventItem == null)
                    return NotFound($"Event with id {id} not found");

                return Ok(eventItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting event {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/events (только организатор)
        [HttpPost]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult<EventResponse>> CreateEvent(CreateEventRequest request)
        {
            try
            {
                var organizerId = GetCurrentUserId();
                var createdEvent = await _eventService.CreateEventAsync(request, organizerId);

                return CreatedAtAction(nameof(GetEvent), new { id = createdEvent.Id }, createdEvent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event");
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/events/{id} (только организатор-владелец)
        [HttpPut("{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> UpdateEvent(Guid id, UpdateEventRequest request)
        {
            try
            {
                var organizerId = GetCurrentUserId();
                var success = await _eventService.UpdateEventAsync(id, request, organizerId);

                if (!success)
                    return Forbid(); // Или NotFound

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating event {id}");
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/events/{id} (только организатор-владелец)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            try
            {
                var organizerId = GetCurrentUserId();
                var success = await _eventService.DeleteEventAsync(id, organizerId);

                if (!success)
                    return Forbid(); // Или NotFound

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting event {id}");
                return BadRequest(ex.Message);
            }
        }

        // POST: api/events/{id}/publish (публикация мероприятия)
        [HttpPost("{id}/publish")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> PublishEvent(Guid id)
        {
            try
            {
                var organizerId = GetCurrentUserId();
                var success = await _eventService.PublishEventAsync(id, organizerId);

                if (!success)
                    return BadRequest("Cannot publish event");

                return Ok(new { message = "Event published successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error publishing event {id}");
                return BadRequest(ex.Message);
            }
        }

        // POST: api/events/{id}/cancel (отмена мероприятия)
        [HttpPost("{id}/cancel")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> CancelEvent(Guid id)
        {
            try
            {
                var organizerId = GetCurrentUserId();
                var success = await _eventService.CancelEventAsync(id, organizerId);

                if (!success)
                    return BadRequest("Cannot cancel event");

                return Ok(new { message = "Event cancelled successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error cancelling event {id}");
                return BadRequest(ex.Message);
            }
        }

        // GET: api/events/my (мероприятия текущего организатора)
        [HttpGet("my")]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult<List<EventResponse>>> GetMyEvents()
        {
            try
            {
                var organizerId = GetCurrentUserId();
                var events = await _eventService.GetEventsByOrganizerAsync(organizerId);

                return Ok(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organizer events");
                return StatusCode(500, "Internal server error");
            }
        }

        // INTERNAL: api/events/{id}/ticket-info (для обновления из Ticket Service)
        // Этот эндпоинт будет вызываться ТОЛЬКО изнутри системы (другим сервисом)
        // Можно защитить API ключом или оставить без аутентификации для упрощения
        [HttpPut("{id}/ticket-info")]
        [AllowAnonymous] // Или использовать API ключ
        public async Task<IActionResult> UpdateTicketInfo(Guid id, UpdateEventTicketInfoRequest request)
        {
            try
            {
                // Простая защита - проверка заголовка
                if (!Request.Headers.ContainsKey("X-Service-Key") ||
                    Request.Headers["X-Service-Key"] != "TicketServiceSecretKey123")
                {
                    return Unauthorized("Invalid service key");
                }

                var success = await _eventService.UpdateTicketInfoAsync(id, request);

                if (!success)
                    return NotFound($"Event with id {id} not found");

                return Ok(new { message = "Ticket info updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating ticket info for event {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // INTERNAL: api/events/{id}/exists (проверка существования мероприятия)
        [HttpGet("{id}/exists")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> EventExists(Guid id)
        {
            try
            {
                var exists = await _eventService.EventExistsAsync(id);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking if event {id} exists");
                return StatusCode(500, "Internal server error");
            }
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (Guid.TryParse(userIdClaim, out Guid userId))
            {
                return userId;
            }

            throw new UnauthorizedAccessException("Invalid user ID");
        }
    }
}
