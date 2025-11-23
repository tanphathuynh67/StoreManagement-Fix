using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("users")]
    public partial class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        [Column("username")]
        public string Username { get; set; } = null!;

        // stored column is 'password' in DB; we rename property to PasswordHash
        [StringLength(255)]
        [Column("password")]
        public string? PasswordHash { get; set; }

        [NotMapped]
        public string? Password { get; set; } // use only for create/update input, never store raw

        [StringLength(100)]
        [Column("full_name")]
        public string? FullName { get; set; }

        [StringLength(50)]
        [Column("role")]
        public string? Role { get; set; } = "staff"; // "admin" or "staff"

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        // Navigation
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
