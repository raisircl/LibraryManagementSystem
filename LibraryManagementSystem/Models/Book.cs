namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public int PublishYear { get; set; }
        public Category Category { get; set; }

    }
}
