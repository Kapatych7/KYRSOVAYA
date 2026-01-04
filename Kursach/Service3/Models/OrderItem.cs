using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TicketService.Models
{
    public class OrderItem
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid OrderId { get; set; }

        [Required]
        public Guid TicketTypeId { get; set; }

        [Required]
        [Range(1, 50)]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        // Вычисляемое поле
        [NotMapped]
        public decimal Subtotal => Quantity * UnitPrice;

        // Навигационные свойства
        [JsonIgnore]
        public virtual Order Order { get; set; } = null!;

        [JsonIgnore]
        public virtual TicketType TicketType { get; set; } = null!;
    }
}
