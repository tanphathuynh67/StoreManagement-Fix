using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("payments")]
    public partial class Payment
    {
        [Key]
        [Column("payment_id")]
        public int PaymentId { get; set; }

        [Required]
        [Column("order_id")]
        public int OrderId { get; set; }

        [Column("amount", TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [StringLength(50)]
        [Column("payment_method")]
        public string? PaymentMethod { get; set; }

        [Column("payment_date")]
        public DateTime? PaymentDate { get; set; }

        // Navigation
        public Order? Order { get; set; }
    }
}
