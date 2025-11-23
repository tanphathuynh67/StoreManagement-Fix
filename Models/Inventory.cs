using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("inventory")]
    public partial class Inventory
    {
        [Key]
        [Column("inventory_id")]
        public int InventoryId { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } 

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public Product? Product { get; set; }
    }
}
