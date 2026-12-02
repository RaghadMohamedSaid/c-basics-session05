
using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    private string password = "secret";

    internal int copiesInStock = 5;

    public string Title;
    public Genre BookGenre { get; set; }
}

class Program
{
    static void Main()
    {
        // Q1
        Book book1 = new Book();
        // Console.WriteLine(book1.password);

        // Compile-time Error ->> password is private.

        // Q2
        Book book2 = new Book();
        Console.WriteLine(book2.copiesInStock);
        // Output: 5 -> internal allows access to a field from anywhere within the same assembly (project).

        // Q3
        Book book3 = new Book();
        book3.Title = "Clean Code";
        Console.WriteLine(book3.Title);

        // Q4
        Book book4 = new Book();
        book4.BookGenre = Genre.Science;
        Console.WriteLine(book4.BookGenre);

        // Q5
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        // Output:
        // 0
        // 1
        // 2


        // Q6
        int genreNumber = 1;
        Genre genre1 = (Genre)genreNumber;
        Console.WriteLine(genre1);

        // Q7
        Genre genre2 = Genre.Fiction;
        string genreText1 = genre2.ToString();
        Console.WriteLine(genreText1);

        // Q8
        string genreText2 = "Science";
        Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText2);
        Console.WriteLine(genre3);

        // Q9
        string genreText3 = "Mystery";
        if (Enum.TryParse(genreText3, out Genre genre4))
        {
            Console.WriteLine(genre4);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }

    }
}
