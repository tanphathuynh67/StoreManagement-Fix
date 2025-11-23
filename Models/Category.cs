using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("categories")]
    public partial class Category
    {
        [Key]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        [Column("category_name")]
        public string CategoryName { get; set; } = null!;

        // Navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
