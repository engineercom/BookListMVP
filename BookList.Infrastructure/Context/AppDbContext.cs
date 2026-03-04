

using BookList.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookList.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //DeleteBehavior.Restrict → Category silinirken kitap silinmesin
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);


       //DeleteBehavior.Cascade → Book silinirse review’lar da silinsin
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Book)
            .WithMany(b => b.Reviews)
            .HasForeignKey(r => r.BookId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Book>().Property(B=>B.Price).HasPrecision(18,2);

        //Global filter:Soft Delete
        modelBuilder.Entity<Book>().HasQueryFilter(b => !b.IsDeleted);
        modelBuilder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<Review>().HasQueryFilter(r => !r.IsDeleted);

        modelBuilder.Entity<Book>().HasData(
            new Book {Id=1, Title="Simyacı",Author="Paulo Coelho",CategoryId=1,IsRead=true,CreatedDate=new DateTime(2024,1,1)},
            new Book {Id=2, Title="Körlük",Author="Jose Saramago",CategoryId=1,IsRead=false,CreatedDate= new DateTime(2024, 1, 1) }
           
            );
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Roman", CreatedDate = new DateTime(2024, 1, 1) },
             new Category { Id = 2, Name = "Bilim", CreatedDate = new DateTime(2024, 1, 1) }
            );
        modelBuilder.Entity<Review>().HasData(
            new Review { Id=1,BookId=1,Rating=5, Comment="Etkileyici",CreatedDate= new DateTime(2024, 1, 1) }
            );
    }
}
