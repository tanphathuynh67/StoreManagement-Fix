using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("suppliers")]
    public partial class Supplier
    {
        [Key]
        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Required, StringLength(100)]
        [Column("name")]
        public string Name { get; set; } = null!;

        [StringLength(20)]
        [Column("phone")]
        public string? Phone { get; set; }

        [StringLength(100), EmailAddress]
        [Column("email")]
        public string? Email { get; set; }

        [Column("address", TypeName = "text")]
        public string? Address { get; set; }

        // Navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
