using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Domain.Entities
{
    [Table("Movies")]
    public class Movie
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("Title")]
        public string Title { get; set; } = null!;

        [Required]
        [Column("ReleaseYear")]
        public int ReleaseYear { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("Director")]
        public string Director { get; set; } = null!;

        [Required]
        [Column("Synopsis")]
        public string? Synopsis { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("PosterLink")]
        public string? PosterLink { get; set; }  

        [Required]
        [MaxLength(255)]
        [Column("TrailerLink")]
        public string? TrailerLink { get; set; }

        [Required]
        [Column("GenreId")]
        public int GenreId { get; set; }

        [ForeignKey("GenreId")]
        public Genre Genre { get; set; } = null!;

        public ICollection<Watchlist> Watchlist { get; set; } = new List<Watchlist>();

        public ICollection<History> Histories { get; set; } = new List<History>();
    }
}
