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
                Console.WriteLine(foundBook);
            }

            Console.WriteLine("-------------");
            Console.WriteLine("| Add Books |");
            Console.WriteLine("-------------");
            int resultAdd = repo.AddBook(new Book() { Id = 0, Title = "Harry Potter et la chambre des secrets", PublishedYear = 1998, Isbn = "978-2070584642" });

            List<Book> books = repo.GetAll().ToList();

            Console.WriteLine($"Id du livre ajouté : {resultAdd}");
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }


            Console.WriteLine("----------------");
            Console.WriteLine("| Update Books |");
            Console.WriteLine("----------------");
            bool resultUpdate = repo.UpdateBook(new Book() { Id = 1, Title = "Test", Isbn ="000-0000000000", PublishedYear = 2000});

            foundBook = repo.GetBookById(1);
            if (!resultUpdate)
            {
                Console.WriteLine("Livre non trouvé.");
            }
            else
            {
                Console.WriteLine(foundBook);
            }

            Console.WriteLine("----------------");
            Console.WriteLine("| Delete Books |");
            Console.WriteLine("----------------");
            bool resultDelete = repo.DeleteBook(1);

            if (!resultDelete)
            {
                Console.WriteLine("Livre non trouvé.");
            }
            else
            {
                Console.WriteLine("Livre supprimé");
            }

            Console.WriteLine("-----------------------");
            Console.WriteLine("| SearchByTitle Books |");
            Console.WriteLine("-----------------------");
            List<Book> foundBooks = repo.SearchByTitle("harry").ToList();
            foreach (var b in foundBooks)
            {
                Console.WriteLine(b);
            }

        }
    }
}
