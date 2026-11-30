using LibraryApp.Interfaces;
using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBookRepository repo = new FakeBookRepository();

            Book? foundBook = repo.GetBookById(1);

            if (foundBook == null) {
                Console.WriteLine("Livre non trouvé.");
            }else
            {
                Console.WriteLine(foundBook.ToString());
            }
        }
    }
}
