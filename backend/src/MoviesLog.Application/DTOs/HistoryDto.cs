using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.DTOs
{
    public class HistoryDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public DateTime DateWatched { get; set; }
        public int Rating { get; set; }
        public string? MovieTitle { get; set; }
        public string? GenreName { get; set; }
        public string? PosterLink { get; set; }
    }
}
