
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
            Title = ValidateTitle(title);
            Author = ValidateAuthor(author);
        }

        public void ChangeTitle(string newTitle)
        {
            Title = ValidateTitle(newTitle);
        }
        public void ChangeAuthor(string newAuthor)
        {
            Author = ValidateAuthor(newAuthor);
        }
        public void ChangeGenre(string? newGenre)
        {
            Genre = string.IsNullOrWhiteSpace(newGenre) ? null : newGenre;
        }
        public void ChangePageCount(int? newPageCount)
        {
            if (newPageCount.HasValue && newPageCount <= 0) throw new ArgumentOutOfRangeException(nameof(newPageCount), "Page Count must be greater than zero. ");
            PageCount = newPageCount;
        }
        public void Rate(int? newRating)
        {
            if(newRating.HasValue && (newRating < 1 || newRating>5)) throw new ArgumentOutOfRangeException(nameof(newRating), "Rating must be between 1-5. ");
            Rating = newRating;
        }
        public void ChangeReview(string? newReview)
        {
            Review = string.IsNullOrWhiteSpace(newReview) ? null : newReview;
        }
        public void ChangeStatus(BookStatus newStatus)
        {
            Status = newStatus;
        }
        private static string ValidateTitle(string? title)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty or whitespace.", nameof(title));
            return title;
        }
        private static string ValidateAuthor(string? author)
        {
            if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author cannot be empty or whitespace.", nameof(author));
            return author;
        }
    }
}
