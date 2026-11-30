using System;
using System.Collections.Generic;
using System.Text;
using LibraryApp.Models;

namespace LibraryApp.Interfaces
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book? GetBookById(int id);
        int AddBook(Book book);
        bool UpdateBook(Book book);
        bool DeleteBook(int id);
        IEnumerable<Book> SearchByTitle(string title);
    }
}
