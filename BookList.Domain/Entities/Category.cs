using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookList.Domain.Entities
{
    public class Category:BaseEntity
    {
        public Category()
        {
            Books = new HashSet<Book>();
        }
        public string Name { get; set; } = null!;
         public ICollection<Book> Books { get; set; }
         
    }
}
