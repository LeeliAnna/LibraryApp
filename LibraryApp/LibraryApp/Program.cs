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

            DisplayTitle("GetByID");
            Book? foundBook = repo.GetBookById(1);

            if (foundBook == null) {
                Console.WriteLine("Livre non trouvé.");
            }else
            {
                Console.WriteLine(foundBook);
            }

            DisplayTitle("Add Books");
            int resultAdd = repo.AddBook(new Book() { Title = "Harry Potter et la chambre des secrets", PublishedYear = 1998, Isbn = "978-2070584642" });

            Console.WriteLine($"Id du livre ajouté : {resultAdd}");
            DisplayBooks(repo.GetAll());

            DisplayTitle("Update Books");
            bool resultUpdate = repo.UpdateBook(new Book() { Title = "Test", Isbn ="000-0000000000", PublishedYear = 2000});

            foundBook = repo.GetBookById(1);
            if (!resultUpdate)
            {
                Console.WriteLine("Livre non trouvé.");
            }
            else
            {
                Console.WriteLine(foundBook);
            }

            DisplayTitle("Delete Books");
            bool resultDelete = repo.DeleteBook(1);

            if (!resultDelete)
            {
                Console.WriteLine("Livre non trouvé.");
            }
            else
            {
                Console.WriteLine("Livre supprimé");
            }

            DisplayTitle("SearchByTitle Books");
            DisplayBooks(repo.SearchByTitle("harry"));

        }

        private static void DisplayBooks(IEnumerable<Book> list)
        {
            foreach (var book in list)
            {
                Console.WriteLine(book);
            }
        }

        private static void DisplayTitle(string title)
        {
            string boxedTitle = $"| {title} |";
            string line = new string('=', boxedTitle.Length);

            Console.WriteLine();
            Console.WriteLine(line);
            Console.WriteLine(boxedTitle);
            Console.WriteLine(line);
            Console.WriteLine();
        }
    }
}
