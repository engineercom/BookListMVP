

namespace BookList.Domain.Entities;

public class Book : BaseEntity
{
    public Book()
    {
            Reviews=new HashSet<Review>();
    }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsRead { get; set; }
    public string Author { get; set; }= null!;
    public decimal Price { get; set; }


    public int CategoryId { get; set; }
    public Category? Category { get; set; } 

    public ICollection<Review> Reviews { get; set; }



}
