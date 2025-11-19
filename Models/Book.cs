namespace TeamApi.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int Pages { get; set; }
        public string Genre { get; set; } = null!;
        public int PublicationYear { get; set; }
    }
}
