using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Domain.Entities
{
    [Table("Watchlist")]
    public class Watchlist
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("UserId")]
        public int UserId { get; set; }

        [Required]
        [Column("MovieId")]
        public int MovieId { get; set; }         

        [Required]
        [Column("DateWatched")]
        public DateTime DateWatched { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [ForeignKey("MovieId")]
        public Movie Movie { get; set; } = null!;

    }
}
