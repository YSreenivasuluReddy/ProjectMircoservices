using BookService.DTOs;
using BookService.DTOs.RequestDTOs;
using BookService.DTOs.ResponseDTOs;
using BookService.Interfaces;
using BookService.Models;

namespace BookService.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IImageService _imageService;

        public BookService(
            IBookRepository bookRepository,
            IImageService imageService)
        {
            _bookRepository = bookRepository;
            _imageService = imageService;
        }

        public async Task<List<BookResponseDto>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllBooksAsync();

            return books.Select(MapToResponse).ToList();
        }

        public async Task<BookResponseDto?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);

            if (book == null)
                return null;

            return MapToResponse(book);
        }

        public async Task<BookResponseDto> AddBookAsync(BookRequestDto dto)
        {
            string? imageUrl = null;

            try
            {
                if (dto.Image != null)
                {
                    imageUrl = await _imageService.UploadImageAsync(dto.Image);
                }

                var book = new Book
                {
                    Title = dto.Title.Trim(),
                    Author = dto.Author.Trim(),
                    Price = dto.Price,
                    Stock = dto.Stock,
                    ImageUrl = imageUrl,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                var savedBook = await _bookRepository.AddBookAsync(book);

                //here MapToResponse is used to convert the Book entity to a BookResponseDto,
                //which is a data transfer object that can be sent back to the client.
                return MapToResponse(savedBook);
            }
            catch
            {
                // Avoid leaving an uploaded file behind if the DB save fails.
                if (imageUrl != null)
                    _imageService.DeleteImage(imageUrl);

                throw;
            }
        }

        public async Task<bool> UpdateBookAsync(int id, BookRequestDto dto)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);

            if (book == null)
                return false;

            string? oldImageUrl = book.ImageUrl;
            string? newImageUrl = null;

            if (dto.Image != null)
            {
                newImageUrl = await _imageService.UploadImageAsync(dto.Image);
            }

            try
            {
                book.Title = dto.Title.Trim();
                book.Author = dto.Author.Trim();
                book.Price = dto.Price;
                book.Stock = dto.Stock;

                if (newImageUrl != null)
                    book.ImageUrl = newImageUrl;

                await _bookRepository.UpdateBookAsync(book);
            }
            catch
            {
                if (newImageUrl != null)
                    _imageService.DeleteImage(newImageUrl);

                throw;
            }

            // Delete the old image only after the database update succeeds.
            if (newImageUrl != null && oldImageUrl != null)
                _imageService.DeleteImage(oldImageUrl);

            return true;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);

            if (book == null)
                return false;

            // Soft delete: keep the image because the record still exists.
            return await _bookRepository.DeleteBookAsync(book);
        }

        public Task<bool> ReserveStockAsync(int bookId, int quantity)
        {
            return _bookRepository.ReserveStockAsync(bookId, quantity);
        }

        public Task<bool> ReleaseStockAsync(int bookId, int quantity)
        {
            return _bookRepository.ReleaseStockAsync(bookId, quantity);
        }

        private static BookResponseDto MapToResponse(Book book)
        {
            return new BookResponseDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                Stock = book.Stock,
                ImageUrl = book.ImageUrl
            };
        }
    }
}