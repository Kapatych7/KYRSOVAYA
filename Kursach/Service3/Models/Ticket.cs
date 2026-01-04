using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TicketService.Models
{
    public class Ticket
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid OrderId { get; set; }

        [Required]
        public Guid TicketTypeId { get; set; }

        [Required]
        public Guid EventId { get; set; } // Для быстрого поиска

        [Required]
        public Guid UserId { get; set; } // Владелец

        [Required]
        [MaxLength(50)]
        public string TicketCode { get; set; } = string.Empty; // Уникальный код

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active"; // Active, Used, Cancelled

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public DateTime? UsedAt { get; set; }

        // Навигационные свойства
        [JsonIgnore]
        public virtual Order Order { get; set; } = null!;

        [JsonIgnore]
        public virtual TicketType TicketType { get; set; } = null!;
    }
}
