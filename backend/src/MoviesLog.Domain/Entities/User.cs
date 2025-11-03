using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoviesLog.Domain.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("Username")]
        public string Username { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        [Column("Email")]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        [Column("PasswordHash")]
        public string PasswordHash { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        [Column("Rol")]
        public string Rol { get; set; } = "Usuario";

        [Required]
        [Column("RegistrationDate")]
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
        public ICollection<History> Histories { get; set; } = new List<History>();
    }
}