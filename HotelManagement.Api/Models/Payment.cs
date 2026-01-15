using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Api.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public string PaymentMode { get; set; } = null!;

        public DateTime PaidAt { get; set; } = DateTime.Now;

        [ForeignKey("OrderId")]
        public Order Order { get; set; } = null!;
    }
}
