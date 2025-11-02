using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.DTOs
{
    public class HistoryAddDto
    {
        public int Userld { get; set; }
        public int Movield { get; set; }
        public int Rating { get; set; }
    }
}
