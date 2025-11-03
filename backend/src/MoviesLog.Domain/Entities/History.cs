using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Domain.Entities
{
    [Table("History")]
    public class History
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
        public DateTime DateWatched { get; set; } 

        [Required]
        [Column("Rating")]
        [Range(1, 10)]
        public int Rating { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
        
        [ForeignKey("MovieId")]
        public Movie Movie { get; set; } = null!;
    }
}
