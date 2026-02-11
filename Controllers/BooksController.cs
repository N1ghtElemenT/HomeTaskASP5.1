using Microsoft.AspNetCore.Mvc;
using BookStoreApi.Data;
using BookStoreApi.Models;
using BookStoreApi.DTOs;

namespace BookStoreApi.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = BookRepository.Books
                .Select(b => new BookResponseDto
                {
                    Id = b.Id,
                    Title = b.Title
                });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById()
        {
            var book = HttpContext.Items["Book"] as Book;

            var response = new BookResponseDto
            {
                Id = book!.Id,
                Title = book.Title
            };

            return Ok(response);
        }

        [HttpPost]
        public IActionResult Add(CreateBookDto dto)
        {
            var newId = BookRepository.Books.Any()
                ? BookRepository.Books.Max(b => b.Id) + 1
                : 1;

            var book = new Book
            {
                Id = newId,
                Title = dto.Title
            };

            BookRepository.Books.Add(book);

            var response = new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = BookRepository.Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            BookRepository.Books.Remove(book);
            return Ok();
        }
    }
}
