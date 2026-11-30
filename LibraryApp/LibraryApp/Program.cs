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

            Console.WriteLine("-----------");
            Console.WriteLine("| GetByID |");
            Console.WriteLine("-----------");
            Book? foundBook = repo.GetBookById(1);

            if (foundBook == null) {
                Console.WriteLine("Livre non trouvé.");
            }else
            {
                Console.WriteLine(foundBook.ToString());
            }
            // supprimer, et afficher le résultat de chaque étape.

            Console.WriteLine("-------------");
            Console.WriteLine("| Add Books |");
            Console.WriteLine("-------------");
            repo.AddBook(new Book() { Id = 0, Title = "Harry Potter et la chambre des secrets", PublishedYear = 1998, Isbn = "978-2070584642" });

            List<Book> books = repo.GetAll().ToList();

            foreach (var book in books)
            {
                Console.WriteLine(book.ToString());
            }


            Console.WriteLine("----------------");
            Console.WriteLine("| Update Books |");
            Console.WriteLine("----------------");
            repo.UpdateBook(new Book() { Id = 1, Title = "Test", Isbn ="0000000000000", PublishedYear = 2000});

            foundBook = repo.GetBookById(1);
            if (foundBook == null)
            {
                Console.WriteLine("Livre non trouvé.");
            }
            else
            {
                Console.WriteLine(foundBook.ToString());
            }

            Console.WriteLine("----------------");
            Console.WriteLine("| Delete Books |");
            Console.WriteLine("----------------");
            repo.DeleteBook(1);

            foundBook = repo.GetBookById(1);
            if (foundBook == null)
            {
                Console.WriteLine("Livre non trouvé.");
            }
            else
            {
                Console.WriteLine(foundBook.ToString());
            }

        }
    }
}
