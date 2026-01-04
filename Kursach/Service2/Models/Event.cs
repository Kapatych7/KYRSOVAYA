using System.ComponentModel.DataAnnotations;

namespace EventService.Models
{
    public class Event
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid OrganizerId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        [MaxLength(200)]
        public string VenueName { get; set; } = string.Empty;

        public string VenueAddress { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public string Status { get; set; } = "Draft"; // Draft, Published, Cancelled, Completed

        // АГРЕГИРОВАННЫЕ данные о билетах (обновляются из Ticket Service)
        public bool TicketsAvailable { get; set; } = false;
        public decimal? MinTicketPrice { get; set; }
        public decimal? MaxTicketPrice { get; set; }
        public int? TotalTickets { get; set; }
        public int? AvailableTickets { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    // DTO для запросов
    public class CreateEventRequest
    {
        [Required]
        [MinLength(3)]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        [MaxLength(200)]
        public string VenueName { get; set; } = string.Empty;

        public string VenueAddress { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }

    public class UpdateEventRequest
    {
        [MinLength(3)]
        [MaxLength(200)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        public DateTime? DateTime { get; set; }

        [MaxLength(200)]
        public string? VenueName { get; set; }

        public string? VenueAddress { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }

    // DTO для ответов
    public class EventResponse
    {
        public Guid Id { get; set; }
        public Guid OrganizerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public string VenueAddress { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = string.Empty;

        // Агрегированные данные для отображения в поиске
        public bool TicketsAvailable { get; set; }
        public decimal? MinTicketPrice { get; set; }
        public decimal? MaxTicketPrice { get; set; }
        public int? TotalTickets { get; set; }
        public int? AvailableTickets { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    // DTO для обновления информации о билетах (из Ticket Service)
    public class UpdateEventTicketInfoRequest
    {
        public bool TicketsAvailable { get; set; }
        public decimal? MinTicketPrice { get; set; }
        public decimal? MaxTicketPrice { get; set; }
        public int? TotalTickets { get; set; }
        public int? AvailableTickets { get; set; }
    }
}
