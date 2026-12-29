using BookService.DTOs;
using BookService.DTOs.RequestDTOs;
using BookService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookService.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/books
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _bookService.GetAllBooksAsync();

            return Ok(books);
        }

        // GET: api/books/1
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);

            if (book == null)
                return NotFound(new { Message = "Book not found." });

            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddBook(
            [FromForm] BookRequestDto dto)
        {
            var result = await _bookService.AddBookAsync(dto);

            return CreatedAtAction(
                nameof(GetBookById),
                new { id = result.BookId },
                result);
        }

        // PUT: api/books/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateBook(
            int id,
            [FromForm] BookRequestDto dto)
        {
            bool updated = await _bookService.UpdateBookAsync(id, dto);

            if (!updated)
                return NotFound(new { Message = "Book not found." });

            return Ok(new { Message = "Book updated successfully." });
        }

        // DELETE: api/books/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            bool deleted = await _bookService.DeleteBookAsync(id);

            if (!deleted)
                return NotFound(new { Message = "Book not found." });

            return Ok(new { Message = "Book deleted successfully." });
        }


        // POST: api/books/1/reserve-stock
        //here {id} is dynamic value that represents the book id.
        // int is used to specify that the id parameter should be an integer.
        //here Authorize policy checks whether the caller is an authenticated OrderService.
        [HttpPost("{id:int}/reserve-stock")]
        [Authorize(Policy = "BookStockService")]
        public async Task<IActionResult> ReserveStock(
            int id,
            [FromBody] StockRequestDto dto)
        {
            bool reserved = await _bookService.ReserveStockAsync(
                id, dto.Quantity);

            if (!reserved)
                return Conflict(new
                {
                    Message = "Book not found or insufficient stock."
                });

            return Ok(new { Message = "Stock reserved successfully." });
        }

        // POST: api/books/1/release-stock
        [HttpPost("{id:int}/release-stock")]
        [Authorize(Policy = "BookStockService")]
        public async Task<IActionResult> ReleaseStock(
            int id,
            [FromBody] StockRequestDto dto)
        {
            bool released = await _bookService.ReleaseStockAsync(
                id, dto.Quantity);

            if (!released)
                return NotFound(new { Message = "Book not found." });

            return Ok(new { Message = "Stock released successfully." });
        }
    }
}