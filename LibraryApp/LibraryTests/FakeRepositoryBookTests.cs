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
         * Istanciation de son propre repos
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
         * Istanciation de son propre repos
         * 1. retourne tous les livres quand liste en contient 
         * 2. retourne une liste vide si elle ne contient rien
         */
        [Fact]
        public void GetAll_ListNotEmpty_ReturnsBooks()
        {
            List<Book> foundBooks = _repoTest.GetAll().ToList();
            Assert.NotNull(foundBooks);
        }

        [Fact]
        public void GetAll_ListEmpty_ReturnEmpty()
        {
            _repoTest.DeleteBook(1);
            _repoTest.DeleteBook(2);
            _repoTest.DeleteBook(3);
            List<Book> foundBooks = _repoTest.GetAll().ToList();
            Assert.Empty(foundBooks);

        }


        /* AddBook
         * 1. Ajout d'un livre complet retourne ID et le livre en entier
         * 2. Ajout d'un livre null retourne -1
         * 3. Ajouter un livre qur une liste vide retourne bien 1 (necessite son propre repos)
         * 4. Ajouter un livre apres avoir supprimer tous les livres donne le bon id
         */
        /* UpdateBook
         * Instanciation d'un nouveau repos
         * 1. essayer d'updater un livre null retourne false
         * 2. essayer d'updater un livre qui n'existe pas retourne false
         * 3. essayer d'updater un livre existant retourne true et a bien ete modifier.
         */
         /* SearchByTitle
         * 1. chercher un livre qui n'existe pas retourne une liste vide
         * 2. chercher un livre avec le titre en lowercase retourne bien le livre
         * 3. chercher un livre qui contient plusieurs fois le meme morceau de titre renvoie un liste avec tous les livres
         * 4. chercher un livre avec un texte vide retourne une liste vide
         */


        
    }
}
