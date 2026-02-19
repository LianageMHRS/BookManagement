using BookManagement.API.DTOs;
using BookManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET api/books
        [HttpGet]
        public IActionResult GetAll() => Ok(_bookService.GetAll());

        // GET api/books/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetById(id);
            return book == null ? NotFound() : Ok(book);
        }

        // POST api/books
        [HttpPost]
        public IActionResult Create([FromBody] BookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = _bookService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT api/books/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = _bookService.Update(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        // DELETE api/books/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _bookService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}