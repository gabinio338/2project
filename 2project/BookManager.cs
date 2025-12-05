using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class BookManager
{
    private List<Book> books = new List<Book>();
    private string filePath = "books.json"; // JSON file

    public BookManager()
    {
        LoadFromFile();
    }

    // Load books from JSON
    private void LoadFromFile()
    {
        if (!File.Exists(filePath))
            return;

        string json = File.ReadAllText(filePath);

        if (!string.IsNullOrWhiteSpace(json))
        {
            books = JsonSerializer.Deserialize<List<Book>>(json);
        }
    }

    // Save books to JSON
    private void SaveToFile()
    {
        string json = JsonSerializer.Serialize(
            books,
            new JsonSerializerOptions { WriteIndented = true }
        );

        File.WriteAllText(filePath, json);
    }

    public void AddBook(Book book)
    {
        books.Add(book);
        SaveToFile();
        Console.WriteLine("The book was successfully added!");
    }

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

    public void SearchByTitle(string title)
    {
        var found = books.Find(b => b.Title.ToLower() == title.ToLower());

        if (found == null)
            Console.WriteLine("No such book found.");
        else
            Console.WriteLine("Found: " + found.ToString());
    }
}

