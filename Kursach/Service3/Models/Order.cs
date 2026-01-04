using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;
using System.Text.Json.Serialization;

namespace TicketService.Models
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; } // Покупатель

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Paid, Cancelled

        public string? PaymentId { get; set; } // ID платежа

        public string? PaymentUrl { get; set; } // URL для оплаты

        // Для API
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public DateTime? PaidAt { get; set; }

        [JsonIgnore]
        public DateTime? CancelledAt { get; set; }

        // Навигационные свойства
        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
