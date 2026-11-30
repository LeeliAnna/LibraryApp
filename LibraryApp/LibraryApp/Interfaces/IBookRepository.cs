using System;
using System.Collections.Generic;
using System.Text;
using LibraryApp.Models;

namespace LibraryApp.Interfaces
{
    public interface IBookRepository
    {
        Book? GetBookById(int id);
        bool DeleteBook(int id);
    }
}
