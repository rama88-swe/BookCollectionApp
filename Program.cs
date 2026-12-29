using System;
using System.Collections.Generic;

static void DisplayCount<T>(List<T> items, string title)
{
    Console.WriteLine($"{title}: {items.Count}");
}

List<Book> books = new()
{
    new Book(1, "Clean Code", "Robert Martin", BookStatus.Available),
    new Book(2, "The Pragmatic Programmer", "Andrew Hunt", BookStatus.Borrowed),
    new Book(3, "C# Basics", "John Smith", BookStatus.Available),
    new Book(4, "Database Fundamentals", "Sarah Connor", BookStatus.Borrowed)
};

Console.WriteLine("Available Books:");
foreach (var book in books)
{
    if (book.Status == BookStatus.Available)
    {
        book.DisplayInfo();
    }
}

Console.WriteLine();
DisplayCount(books, "Books Count");

Console.WriteLine();
Console.WriteLine("All Book Titles:");
IEnumerable<Book> displayedBooks = books;
foreach (var book in displayedBooks)
{
    Console.WriteLine(book.Title);
}

Dictionary<int, Book> booksById = new();
foreach (var book in books)
{
    booksById[book.Id] = book;
}

int bookId = 2;
Console.WriteLine();
Console.WriteLine($"Searching for Book Id: {bookId}");

if (booksById.TryGetValue(bookId, out Book? foundBook))
{
    Console.WriteLine($"Book Found Title: {foundBook.Title} Status: {foundBook.Status}");
}
else
{
    Console.WriteLine("Book was not found.");
}