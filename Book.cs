using System;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public BookStatus Status { get; set; }

    public Book(int id, string title, string author, BookStatus status)
    {
        Id = id;
        Title = title;
        Author = author;
        Status = status;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Id: {Id} Title: {Title} Author: {Author} Status: {Status}");
    }
}