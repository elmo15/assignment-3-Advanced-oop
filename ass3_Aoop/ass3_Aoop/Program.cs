using System;
using System.Collections.Generic;

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public DateTime PublicationDate { get; set; }

    public Book(string title, string author, string isbn, DateTime publicationDate)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        PublicationDate = publicationDate;
    }
}
public class BookFunctions
{
    public void GetTitle(Book b)
    {
        Console.WriteLine("Title: " + b.Title);
    }

    public void GetAuthor(Book b)
    {
        Console.WriteLine("Author: " + b.Author);
    }

    public void GetISBN(Book b)
    {
        Console.WriteLine("ISBN: " + b.ISBN);
    }

    public void GetPublicationDate(Book b)
    {
        Console.WriteLine("Publication Date: " + b.PublicationDate.ToShortDateString());
    }
}

public delegate void BookDelegate(Book b);

public class BookProcessor
{
    private List<Book> books;

    public BookProcessor(List<Book> books)
    {
        this.books = books;
    }

    public void ProcessBooksCustom(BookDelegate del)
    {
        foreach (Book b in books)
        {
            del(b);
        }
    }

    public void ProcessBooks(Action<Book> action)
    {
        foreach (Book b in books)
        {
            action(b);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Book> library = new List<Book>
        {
            new Book("C# Basics", "John Smith", "111-ABC", new DateTime(2020, 5, 1)),
            new Book("Advanced C#", "Jane Doe", "222-DEF", new DateTime(2021, 7, 15)),
            new Book("Design Patterns", "Mark Brown", "333-GHI", new DateTime(2019, 11, 10))
        };

        BookFunctions bf = new BookFunctions();
        BookProcessor processor = new BookProcessor(library);

        Console.WriteLine("---- Using User Defined Delegate ----");
        BookDelegate titleDelegate = new BookDelegate(bf.GetTitle);
        processor.ProcessBooksCustom(titleDelegate);

        Console.WriteLine("\n---- Using Built-in Delegate ----");
        processor.ProcessBooks(bf.GetAuthor);

        Console.WriteLine("\n---- Using Anonymous Method (GetISBN) ----");
        processor.ProcessBooks(delegate (Book b)
        {
            Console.WriteLine("ISBN: " + b.ISBN);
        });

        Console.WriteLine("\n---- Using Lambda Expression (GetPublicationDate) ----");
        processor.ProcessBooks(b => Console.WriteLine("Publication Date: " + b.PublicationDate.ToShortDateString()));
    }
}
