using BookManagement.API.DTOs;
using BookManagement.API.Models;

namespace BookManagement.API.Services
{
    public class BookService : IBookService
    {
        private readonly List<Book> _books = new();
        private int _nextId = 1;

        public IEnumerable<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public Book Create(BookDto dto)
        {
            var book = new Book
            {
                Id = _nextId++,
                Title = dto.Title,
                Author = dto.Author,
                Isbn = dto.Isbn,
                PublicationDate = dto.PublicationDate
            };
            _books.Add(book);
            return book;
        }

        public Book? Update(int id, BookDto dto)
        {
            var book = GetById(id);
            if (book == null) return null;

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Isbn = dto.Isbn;
            book.PublicationDate = dto.PublicationDate;
            return book;
        }

        public bool Delete(int id)
        {
            var book = GetById(id);
            if (book == null) return false;
            _books.Remove(book);
            return true;
        }
    }
}