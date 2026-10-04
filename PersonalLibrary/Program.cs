using PersonalLibrary;



List<Book> books = new List<Book>();
Book book = CreateBookFromInput();
books.Add(book);
Console.WriteLine($"\"{book.Title}\" was added successfully");

static Book CreateBookFromInput()
{
    string title = ReadRequiredInput("title");
    string author = ReadRequiredInput("author");
    return new Book(title,author);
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



