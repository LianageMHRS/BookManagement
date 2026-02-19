using BookManagement.API.DTOs;
using BookManagement.API.Models;

namespace BookManagement.API.Services
{
    public interface IBookService
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        Book Create(BookDto dto);
        Book? Update(int id, BookDto dto);
        bool Delete(int id);
    }
}