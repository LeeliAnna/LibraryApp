using LibraryApp.Interfaces;
using LibraryApp.Models;
using LibraryApp.Repositories;

namespace LibraryApp.Tests
{
    public class FakeRepositoryBookTests
    {
        private readonly IBookRepository _repoTest;

        public FakeRepositoryBookTests()
        {
            _repoTest = new FakeBookRepository();
        }

        /* GetBookById
         * 1. retourne un livre avec un bon id
         * 2. retourn null avec un Id inconnu
         */
        [Fact]
        public void GetBookById_ValidId_ReturnsBook()
        {
            Book? foundBook = _repoTest.GetBookById(1);

            Assert.NotNull(foundBook);

            Assert.Equal("Dune", foundBook.Title);
        }

        [Fact]
        public void GetBookById_UnknownId_ReturnsNull()
        {
            Book? foundBook = _repoTest.GetBookById(999);
            Assert.Null(foundBook);
        }

        /* DeleteBook
         * 1. Retourn True quand livre supprimer et get book by ID retourne null
         * 2. retourne False quand livre non existant
         */
        [Fact]
        public void DeleteBook_ExistingId_ReturnsTrueAndRemovesBook()
        {
            bool result = _repoTest.DeleteBook(1);
            Assert.True(result);

            Book? foundBook = _repoTest.GetBookById(1);
            Assert.Null(foundBook);
        }

        [Fact]
        public void DeleteBook_UnknownId_ReturnsFalse()
        {
            bool result = _repoTest.DeleteBook(999);
            Assert.False(result);
        }

        /* GetAll
         * 1. retourne tous les livres quand liste en contient 
         * 2. retourne une liste vide si elle ne contient rien
         */
        [Fact]
        public void GetAll_ListNotEmpty_ReturnsBooks()
        {
            List<Book> foundBooks = _repoTest.GetAll().ToList();
            Assert.Equal(3, foundBooks.Count);
        }

        [Fact]
        public void GetAll_AllBooksDeleted_ReturnsEmptyList()
        {
            _repoTest.DeleteBook(1);
            _repoTest.DeleteBook(2);
            _repoTest.DeleteBook(3);

            List<Book> foundBooks = _repoTest.GetAll().ToList();

            Assert.Empty(foundBooks);

        }


        /* AddBook
         * 1. Ajout d'un livre complet retourne ID et le livre en entier
         * 2. Ajout livre avec incorrect ID retourne le bon ID;
         * 3. Ajout d'un livre null retourne -1
         * 4. Ajouter un livre apres avoir supprimer tous les livres donne le bon id
         */

        [Fact]
        public void AddBook_IdGivenByCaller_IgnoresItAndReturnsNewId()
        {
            int result = _repoTest.AddBook(new Book { Id = 99, Title = "Test", PublishedYear = 2025, Isbn = "1254873965784" });

            Assert.Equal(4, result);

            Book? foundBook = _repoTest.GetBookById(result);
            Assert.NotNull(foundBook);
            Assert.Equal("Test", foundBook.Title);
        }

        [Fact]
        public void AddBook_NullBook_ReturnsMinusOne()
        {
            int result = _repoTest.AddBook(null!);
            Assert.Equal(-1, result);
        }

        [Fact]
        public void AddBook_AfterDeleteAll_ReturnsIdFour()
        {
            _repoTest.DeleteBook(1);
            _repoTest.DeleteBook(2);
            _repoTest.DeleteBook(3);

            int result = _repoTest.AddBook(new Book() { Id = 0, Title = "Test", PublishedYear = 2025, Isbn = "1254873965784" });
            Assert.Equal(4, result);
        }

        /* UpdateBook
         * 1. essayer d'updater un livre null retourne false
         * 2. essayer d'updater un livre qui n'existe pas retourne false
         * 3. essayer d'updater un livre existant retourne true et a bien ete modifier.
         */
        [Fact]
        public void UpdateBoo_BookNull_ReturnsFalse()
        {
            bool result = _repoTest.UpdateBook(null!);
            Assert.False(result);
        }

        [Fact]
        public void UpdateBook_UnknowBook_ReturnsFalse()
        {
            Book falseBook = new Book() { Id = 99, Title = "Test", Isbn = "1236548956214", PublishedYear = 9999 };
            bool result = _repoTest.UpdateBook(falseBook);
            Assert.False(result);
        }

        [Fact]
        public void UpdateBook_KnownBook_ReturnTrueAndMidified()
        {
            Book? bookToModified = _repoTest.GetBookById(1);
            Assert.NotNull(bookToModified);
            bookToModified.Title = "Test";

            bool result = _repoTest.UpdateBook(bookToModified);
            Assert.True(result);

            Book? bookModified = _repoTest.GetBookById(1);
            Assert.NotNull(bookModified);
            Assert.Equal("Test", bookModified.Title);
        }



        /* SearchByTitle
        * 1. chercher un livre qui n'existe pas retourne une liste vide
        * 2. chercher un livre avec le titre en lowercase retourne bien le livre
        * 3. chercher un livre qui contient plusieurs fois le meme morceau de titre renvoie un liste avec tous les livres
        * 4. chercher un livre avec un texte vide retourne une liste vide
        */



    }
}
