using System;
using System.Collections.Generic;
using System.Text;
using LibraryApp.Interfaces;
using LibraryApp.Models;

namespace LibraryApp.Repositories
{
    public class FakeBookRepository : IBookRepository
    {
        private List<Book> _books;
        private int _lastId = 0;

        public FakeBookRepository()
        {
            _books = new List<Book>();
            _books.Add(new Book { Id = 1, Title = "Dune", PublishedYear = 1965, Isbn = "978-0441172719" });
            _books.Add(new Book { Id = 2, Title = "Harry Potter à l'école des sorciers", PublishedYear = 1998, Isbn = "978-2070584628" });
            _books.Add(new Book { Id = 3, Title = "Ramsès : Le Fils de la lumière", PublishedYear = 1995, Isbn = "978-2266073354" });
            _lastId = _books.Max(b => b.Id);
        }


        public Book? GetBookById(int id)
        {
            return _books.Find(b => b.Id == id);
        }

        public bool DeleteBook(int id)
        {
            return _books.RemoveAll(b => b.Id == id) > 0;
        }

        public IEnumerable<Book> GetAll()
        {
            return _books;
        }

        public int AddBook(Book book)
        {
            if (book == null) return -1;
            _lastId++;
            book.Id = _lastId;
            _books.Add(book);
            return book.Id;
        }

        public bool UpdateBook(Book book)
        {
            if (book == null) return false;        
            int index = _books.FindIndex(b => b.Id == book.Id);
            if(index == -1) return false;
            _books[index] = book;
            return true;               
        }

        public IEnumerable<Book> SearchByTitle(string title)
        {
            List<Book> foundBooks = new List<Book>();
            if (string.IsNullOrWhiteSpace(title)) return foundBooks;
            foreach (var book in _books)
            {
                if (book.Title.Contains(title,StringComparison.OrdinalIgnoreCase)) foundBooks.Add(book); 
            }
            return foundBooks;
        }
    }
}
