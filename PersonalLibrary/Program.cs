using PersonalLibrary;



List<Book> books = new List<Book>();
Book book = CreateBookFromInput();
books.Add(book);
Console.WriteLine($"\"{book.Title}\" with \"{book.PageCount}\"  and \"{book.Status}\"pages was added successfully");

static Book CreateBookFromInput()
{
    string title = ReadRequiredInput("title");
    string author = ReadRequiredInput("author");
    Book book = new Book(title,author);
    //pagecount
    while (true)
    {
        Console.Write("Please enter page count (optional): ");
        string? pageCountInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(pageCountInput)) break;
        if(!int.TryParse(pageCountInput, out int pageCount)){
            Console.WriteLine("Page count must be a number");
            continue;
        }
        try
        {
            book.ChangePageCount(pageCount);
            break;
        }
        catch(BookValidationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    //genre
    Console.Write("Please enter genre (optional): ");
    string? genre = Console.ReadLine();
    book.ChangeGenre(genre);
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



