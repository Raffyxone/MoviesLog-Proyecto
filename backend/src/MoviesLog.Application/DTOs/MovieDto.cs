using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.DTOs
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int ReleaseYear { get; set; }
        public string Director { get; set; } = null!;
        public string? Synopsis { get; set; }
        public string? PosterLink { get; set; }
        public string? TrailerLink { get; set; }
        public int GenreId { get; set; }
        public string? GenreName { get; set; }
    }
}
