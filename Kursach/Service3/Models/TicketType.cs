using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;
using System.Text.Json.Serialization;

namespace TicketService.Models
{
    public class TicketType
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid EventId { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; 

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 10000)]
        public int QuantityTotal { get; set; }

        [Required]
        [Range(0, 10000)]
        public int QuantityAvailable { get; set; }

        [Range(1, 20)]
        public int MaxPerOrder { get; set; } = 10;

        [JsonIgnore]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        [JsonIgnore]
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
