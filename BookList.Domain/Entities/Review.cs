using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookList.Domain.Entities
{
    public class Review:BaseEntity
    {
        public string? Comment { get; set; } 
        public int Rating { get; set; }//1-5 arası bir değer alabilir

        public int BookId { get; set; }
        public Book? Book { get; set; } 
    }
}
