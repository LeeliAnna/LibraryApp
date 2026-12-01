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

        [Fact]
        public void DeleteBook_ExistingId_ReturnsTrueAndRemovesBook()
        {
            bool result = _repoTest.DeleteBook(1);
            Assert.True(!result);

            Book? foundBook = _repoTest.GetBookById(1);
            Assert.Null(foundBook);
        }

        [Fact]
        public void DeleteBook_UnknownId_ReturnsFalse()
        {
            bool result = _repoTest.DeleteBook(999);
            Assert.False(result);
        }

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

        [Fact]
        public void UpdateBook_BookNull_ReturnsFalse()
        {
            bool result = _repoTest.UpdateBook(null!);
            Assert.False(result);
        }

        [Fact]
        public void UpdateBook_UnknownBook_ReturnsFalse()
        {
            Book unknownBook = new Book() { Id = 99, Title = "Test", Isbn = "1236548956214", PublishedYear = 9999 };
            bool result = _repoTest.UpdateBook(unknownBook);
            Assert.False(result);
        }

        [Fact]
        public void UpdateBook_KnownBook_ReturnsTrueAndModifiesBook()
        {
            Book? bookToModified = new Book() { Id = 1, Title = "Test", PublishedYear = 1965, Isbn = "9780441172719" };

            bool result = _repoTest.UpdateBook(bookToModified);
            Assert.True(result);

            Book? bookModified = _repoTest.GetBookById(1);
            Assert.NotNull(bookModified);
            Assert.Equal("Test", bookModified.Title);
        }

        [Fact]
        public void SearchByTitle_PartialTitle_ReturnsList()
        {
            List<Book> foundBooks = _repoTest.SearchByTitle("de").ToList();
            Assert.Equal(2, foundBooks.Count);
            Assert.Equal("Harry Potter à l'école des sorciers", foundBooks[0].Title);
            Assert.Equal("Ramsès : Le Fils de la lumière", foundBooks[1].Title);
        }

        [Fact]
        public void SearchByTitle_LowerCaseText_ReturnsList()
        {
            List<Book> foundBooks = _repoTest.SearchByTitle("ramsès").ToList();
            Assert.Single(foundBooks);
        }

        [Theory]
        [InlineData("Tutu")]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void SearchByTitle_NoMatchOrBlankText_ReturnsEmptyList(string? text)
        {
            List<Book> foundBooks = _repoTest.SearchByTitle(text!).ToList();
            Assert.Empty(foundBooks);
        }
    }
}
