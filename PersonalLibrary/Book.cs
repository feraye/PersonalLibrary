
namespace PersonalLibrary
{
    public class Book
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string? Genre { get; private set; }
        public int? PageCount { get; private set; }
        public BookStatus Status { get; private set; } =BookStatus.WantToRead; // Default status is WantToRead
        public int? Rating { get; private set; } // Rating from 1 to 5
        public string? Review { get; private set; }

        public Book(string title, string author)
        {
            if(string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty or whitespace.", nameof(title));
            if(string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author cannot be empty or whitespace.", nameof(author));
            Title = title;
            Author = author;
        }
    }
}
