
namespace LibraryManagementSystem.Models
{
    public class BookRepo : IBookRepo
    {
        private readonly IBookRepo bookRepo;
        List<Book> books;
        public BookRepo()
        {
            books = new List<Book>()
            {
                new Book { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 10.99m, PublishYear = 1925, Category = Category.Fiction },
                new Book { ID = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 12.99m, PublishYear = 1960, Category = Category.Science },
                new Book { ID = 3, Title = "1984", Author = "George Orwell", Price = 9.99m, PublishYear = 1949, Category = Category.Art },
                new Book { ID = 4, Title = "Pride and Prejudice", Author = "Jane Austen", Price = 11.99m, PublishYear = 1813, Category = Category.Mystery },
                new Book { ID = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Price = 8.99m, PublishYear = 1951, Category = Category.Music },
            };
        }
        public void CreateBook(Book book)
        {
           if(books.Count > 0)
            {
                book.ID = books.Max(b => b.ID) + 1;
            }
            else
            {
                book.ID = 1;
            }
            books.Add(book);
        }

        public void DeleteBook(Book book)
        {
            books.Remove(book);
        }

        public List<Book> GetBooks()
        {
            return books;
        }

        public void UpdateBook(Book book)
        {
            var existingBook = books.FirstOrDefault(b => b.ID == book.ID);
            if (existingBook != null)
            {
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.Price = book.Price;
                existingBook.PublishYear = book.PublishYear;
                existingBook.Category = book.Category;
            }
            else
            {
                throw new Exception("Book not found");
            }
        }
    }
}
