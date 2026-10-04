using PersonalLibrary;



List<Book> books = new List<Book>();
Book book = CreateBookFromInput();
books.Add(book);
Console.WriteLine($"\"{book.Title}\" with \"{book.PageCount}\" pages was added successfully");

static Book CreateBookFromInput()
{
    string title = ReadRequiredInput("title");
    string author = ReadRequiredInput("author");
    Book book = new Book(title,author);
    while (true)
    {
        Console.Write("Please enter page count (optional): ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) break;
        if(!int.TryParse(input, out int result)){
            Console.WriteLine("Page count must be a number");
            continue;
        }
        try
        {
            book.ChangePageCount(result);
            break;
        }
        catch(ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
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



