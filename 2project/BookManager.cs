using System;
using System.Collections.Generic;
using System.IO;

public class BookManager
{
    private List<Book> books = new List<Book>();
    private string filePath = "books.txt"; // file where books will be stored

    // Constructor loads books when the program starts
    public BookManager()
    {
        LoadFromFile();
    }

    // Read books from file
    private void LoadFromFile()
    {
        if (!File.Exists(filePath))
            return;

        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
        {
            var parts = line.Split('|');

            if (parts.Length == 3)
            {
                string title = parts[0];
                string author = parts[1];
                int year = int.Parse(parts[2]);

                books.Add(new Book(title, author, year));
            }
        }
    }

    // Write all books to file
    private void SaveToFile()
    {
        List<string> lines = new List<string>();

        foreach (var book in books)
        {
            lines.Add($"{book.Title}|{book.Author}|{book.Year}");
        }

        File.WriteAllLines(filePath, lines);
    }

    // Add a book and save it to file
    public void AddBook(Book book)
    {
        books.Add(book);
        SaveToFile();
        Console.WriteLine("The book was successfully added!");
    }

    // Show all stored books
    public void ShowAllBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        Console.WriteLine("Books List:");
        foreach (var book in books)
        {
            Console.WriteLine(book.ToString());
        }
        Console.WriteLine();
    }

    // Search a book by title
    public void SearchByTitle(string title)
    {
        var found = books.Find(b => b.Title.ToLower() == title.ToLower());

        if (found == null)
            Console.WriteLine("No such book was found.");
        else
            Console.WriteLine("Found: " + found.ToString());
    }
}
