using System;
using System.Collections.Generic;
using System.Text;

namespace week2.models;

 abstract class LibraryItem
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
        PublishDate = publishDate;
    }

    public int Id { get; set; }
    public string Title { get;  }
    public string Author { get; }
    public int Pages { get; }
    public int Stock { get; private set; }
    // No future-date check on purpose: pre-orders are allowed.
    public DateTime PublishDate { get; }
    
}
