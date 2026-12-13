using System;
using System.Collections.Generic;
using System.Text;

using week2.data;
namespace week2.models;

 abstract class LibraryItem : IEnitiy
{
    protected LibraryItem(string title, string author, int pages, int stock, DateTime publishDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        if (pages <= 0)
            throw new ArgumentOutOfRangeException(nameof(pages), "Pages must be positive.");
        if (stock < 0)
            throw new ArgumentOutOfRangeException(nameof(stock), "stock cannot be negative.");

        Title = title;
        Author = author;
        Pages = pages;
        Stock = stock;
        TotalCopies = stock;
        PublishDate = publishDate;
    }

    public int Id { get; set; }
    public string Title { get;  }
    public string Author { get; }
    public int Pages { get; }
    public int Stock { get; private set; }
    public int TotalCopies { get; private set; }
    // No future-date check on purpose: pre-orders are allowed.
    public DateTime PublishDate { get; }

    virtual public void PrintInfo()
    {
        Console.WriteLine("------------------------------------------------------------------------------------------------------------");
        Console.WriteLine($"id: {Id} | Title: {Title} | Author: {Author} | Pages: {Pages} | Stock: {Stock} | Publish Date: {PublishDate.ToShortDateString()}");
        Console.WriteLine("------------------------------------------------------------------------------------------------------------");

    }
    public void Borrow()
    {
        if (Stock <= 0)
            throw new InvalidOperationException("Item is out of stock.");
        Stock--;
    }
    public void Return()
    {
        if(Stock >= TotalCopies)
            throw new InvalidOperationException("Cannot return more items than total copies.");

        Stock++;
    }
}
