using BookService.Data;
using BookService.Interfaces;
using BookService.Models;
using Microsoft.EntityFrameworkCore;

namespace BookService.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly BookDbContext _context;

        public BookRepository(BookDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            //here AsNoTracking is used to improve performance by not tracking the entities in the context,
            //since we are only reading data and not modifying it.
            //This can reduce memory usage and improve query performance.
            return await _context.Books
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .FirstOrDefaultAsync(x => x.BookId == id && x.IsActive);
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task UpdateBookAsync(Book book)
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteBookAsync(Book book)
        {
            book.IsActive = false;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ReserveStockAsync(int bookId, int quantity)
        {
            int affectedRows = await _context.Books
                .Where(x =>
                    x.BookId == bookId &&
                    x.IsActive &&
                    x.Stock >= quantity)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        x => x.Stock,
                        x => x.Stock - quantity));

            return affectedRows > 0;
        }

        public async Task<bool> ReleaseStockAsync(int bookId, int quantity)
        {
            int affectedRows = await _context.Books
                .Where(x => x.BookId == bookId && x.IsActive)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        x => x.Stock,
                        x => x.Stock + quantity));

            return affectedRows > 0;
        }
    }
}