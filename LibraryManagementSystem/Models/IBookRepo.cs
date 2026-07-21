namespace LibraryManagementSystem.Models
{
    public interface IBookRepo
    {
        List<Book> GetBooks();
        void CreateBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(Book book);
       
    }
}
