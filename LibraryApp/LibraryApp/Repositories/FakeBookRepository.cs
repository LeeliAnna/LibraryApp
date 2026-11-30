using System;
using System.Collections.Generic;
using System.Text;
using LibraryApp.Interfaces;
using LibraryApp.Models;

namespace LibraryApp.Repositories
{
    public class FakeBookRepository : IBookRepository
    {
        private List<Book> _books = new() { new Book { Id = 1, Title = "Dune" } };

        public Book? GetBookById(int id)
        {
            return _books.Find(b => b.Id == id);
        }

        public bool DeleteBook(int id)
        {
            return _books.RemoveAll(b => b.Id == id) > 0;
        }
    }
}
