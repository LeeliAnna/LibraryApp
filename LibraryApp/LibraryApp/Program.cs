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

            DisplayResult(foundBook != null, foundBook?.ToString(), "Livre non trouvé.");

            DisplayTitle("Add Books");
            int resultAdd = repo.AddBook(new Book() { Title = "Harry Potter et la chambre des secrets", PublishedYear = 1998, Isbn = "978-2070584642" });

            Console.WriteLine($"Id du livre ajouté : {resultAdd}");
            DisplayBooks(repo.GetAll());

            DisplayTitle("Update Books");
            bool resultUpdate = repo.UpdateBook(new Book() { Id = 1, Title = "Test", Isbn ="000-0000000000", PublishedYear = 2000});

            foundBook = repo.GetBookById(1);
            DisplayResult(resultUpdate, foundBook?.ToString(), "Livre non trouvé.");

            DisplayTitle("Delete Books");
            bool resultDelete = repo.DeleteBook(1);

            DisplayResult(resultDelete, "Livre supprimé", "Livre non trouvé.");

            DisplayTitle("SearchByTitle Books");
            DisplayBooks(repo.SearchByTitle("harry"));

        }

        private static void DisplayBooks(IEnumerable<Book> books)
        {
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }
        }

        private static void DisplayTitle(string title)
        {
            string boxedTitle = $"|     {title.Trim()}     |";
            string line = new string('=', boxedTitle.Length);

            Console.WriteLine();
            Console.WriteLine(line);
            Console.WriteLine(boxedTitle);
            Console.WriteLine(line);
            Console.WriteLine();
        }

        private static void DisplayResult(bool isSuccess, string? successText, string failureText)
        {
            Console.WriteLine(isSuccess ? successText : failureText);
        }
    }
}
