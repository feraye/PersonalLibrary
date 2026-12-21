using PersonalLibrary;

List<Book> books = new List<Book>();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Add a book");
    Console.WriteLine("2 - List books");
    Console.WriteLine("3 - Exit");
    Console.Write("Choose an option: ");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Book book = CreateBookFromInput();
        books.Add(book);
        Console.WriteLine($"\"{book.Title}\" by {book.Author} was added.");
    }
    else if (choice == "2")
    {
        ListBooks(books);
    }
    else if (choice == "3")
    {
        break;
    }
    else
    {
        Console.WriteLine("Please choose 1, 2 or 3.");
    }
}

static Book CreateBookFromInput()
{
    string title = ReadRequiredInput("title");
    string author = ReadRequiredInput("author");
    Book book = new Book(title, author);
    //pagecount
    while (true)
    {
        Console.Write("Please enter page count (optional): ");
        string? pageCountInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(pageCountInput)) break;
        if (!int.TryParse(pageCountInput, out int pageCount))
        {
            Console.WriteLine("Page count must be a number");
            continue;
        }
        try
        {
            book.ChangePageCount(pageCount);
            break;
        }
        catch (BookValidationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    //genre
    Console.Write("Please enter genre (optional): ");
    string? genre = Console.ReadLine();
    book.ChangeGenre(genre);
    //status
    while (true)
    {
        Console.Write("Please select status (1-WantToRead(default) 2-Reading 3-Finished): ");
        string? statusInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(statusInput)) break;
        if (!int.TryParse(statusInput, out int status))
        {
            Console.WriteLine("Status must be a number");
            continue;
        }
        if (status < 1 || status > 3)
        {
            Console.WriteLine("Status must be 1, 2, 3 or skipped");
            continue;
        }
        book.ChangeStatus((BookStatus)(status - 1));
        break;
    }
    //rating and review
    if (book.Status == BookStatus.Finished)
    {
        while (true)
        {
            Console.Write("Please rate the book (1-5, optional): ");
            string? ratingInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ratingInput)) break;
            if (!int.TryParse(ratingInput, out int rating))
            {
                Console.WriteLine("Rating must be a number (1-5)");
                continue;
            }
            try
            {
                book.Rate(rating);
                break;
            }
            catch (BookValidationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        Console.Write("Please enter review (optional): ");
        string? review = Console.ReadLine();
        book.ChangeReview(review);
    }

    return book;
}
static string ReadRequiredInput(string fieldName)
{
    while (true)
    {
        Console.Write($"Please enter {fieldName}: ");
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) return input;
        Console.WriteLine($"Please enter a valid {fieldName}");
    }
}

static void ListBooks(List<Book> books)
{
    if (books.Count == 0)
    {
        Console.WriteLine("Your library is empty.");
        return;
    }

    foreach (Book book in books)
    {
        string line = $"- {book.Title} by {book.Author} ({book.Status})";
        if (book.PageCount.HasValue) line += $", {book.PageCount} pages";
        if (book.Rating.HasValue) line += $", rated {book.Rating}/5";
        Console.WriteLine(line);
    }
}