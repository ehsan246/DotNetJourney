interface IReadable
{
    void DisplayInfo(); // ✅ ONLY method signature
}

class Book : IReadable
{// creating ireadble

    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
    
    public virtual void DisplayInfo() // book class methode
    {
        Console.WriteLine($"{Title} by {Author} ({Year})");
    }
}
class FictionBook : Book
{
    public string Genre { get; set; }

    public FictionBook(string title, string author, int year, string genre)
        : base(title, author, year)
    {
        Genre = genre;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"[Fiction - {Genre}] {Title} by {Author} ({Year})");
    }
}

class NonFictionBook : Book
{
    public string Subject { get; set; }

    public NonFictionBook(string title, string author, int year, string subject)
        : base(title, author, year)
    {
        Subject = subject;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"[Non-Fiction - {Subject}] {Title} by {Author} ({Year})");

    }
}


// Main Firse exicution section
class Program
{
    static void Main(string[] args)
    {
        List<Book> library = new List<Book>();

        library.Add(new FictionBook("Dune", "Frank Herbert", 1965, "Sci-Fi"));
        library.Add(new NonFictionBook("Clean Code", "Robert Martin", 2008, "Programming"));
        library.Add(new FictionBook("1984", "George Orwell", 1949, "Dystopian"));

        Console.WriteLine("----- My Library -----");

        foreach (Book book in library)
        {
            book.DisplayInfo();
        }
    }
}