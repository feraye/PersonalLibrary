using PersonalLibrary;



List<Book> books = new List<Book>();
string title = ReadRequiredInput("title");
string author = ReadRequiredInput("author");
Book newBook = new(title, author);
static string ReadRequiredInput(string fieldName)
{
    Console.WriteLine("Please enter " + fieldName);
    string? input = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Please enter " + fieldName);
        input = Console.ReadLine();
    }
    return input;
}//string
