using System;
using System.Collections.Generic;
using System.Text;
using LibraryApp.Interfaces;
using LibraryApp.Models;

namespace LibraryApp.Repositories
{
    public class FakeBookRepository : IBookRepository
    {
        private List<Book> _books = new() {
            new Book { Id = 1, Title = "Dune", PublishedYear = 1965, Isbn = "9780441172719" },
            new Book {Id = 2 , Title = "Harry Potter à l'école des sorciers", PublishedYear = 1998, Isbn ="9782070584628"}, 
            new Book{ Id = 3, Title = "Ramsès : Le Fils de la lumière", PublishedYear = 1995, Isbn = "2266073354" } 
        };
        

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
            int newId = (_books.Count == 0) ? 1 : _books.Max(b => b.Id) + 1;
            book.Id = newId;
            _books.Add(book);
            return newId;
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
            foreach (var book in _books)
            {
                if (book.Title.Contains(title,StringComparison.OrdinalIgnoreCase)) foundBooks.Add(book); 
            }
            return foundBooks;
        }
    }
}
