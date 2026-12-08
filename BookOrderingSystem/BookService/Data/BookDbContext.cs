using BookService.Models;
using Microsoft.EntityFrameworkCore;

namespace BookService.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(x => x.BookId);

                entity.Property(x => x.Title)
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(x => x.Author)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(x => x.Price)
                      .HasPrecision(18, 2);

                entity.Property(x => x.Stock)
                      .IsRequired();

                entity.Property(x => x.ImageUrl)
                      .HasMaxLength(500);

                entity.Property(x => x.IsActive)
                      .HasDefaultValue(true);
            });
        }
    }
}