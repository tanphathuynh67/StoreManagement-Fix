using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("products")]
    public partial class Product
    {
        [Key]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }

        [Column("supplier_id")]
        public int? SupplierId { get; set; }

        [Required, StringLength(100)]
        [Column("product_name")]
        public string ProductName { get; set; } = null!;

        [StringLength(50)]
        [Column("barcode")]
        public string? Barcode { get; set; }

        [Column("price", TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [StringLength(20)]
        [Column("unit")]
        public string? Unit { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        // Navigation
        public Category? Category { get; set; }
        public Supplier? Supplier { get; set; }

        public Inventory? Inventory { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
