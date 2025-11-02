using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.DTOs
{
    public class GenreDto
    {
        public int Id { get; set; }
        public string GenreName { get; set; } = null!;
    }
}
