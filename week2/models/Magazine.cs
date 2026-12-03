using System;
using System.Collections.Generic;
using System.Text;

namespace week2.models;

internal class Magazine: LibraryItem
{
    public Magazine(string title, string author, int pages, int stock, DateTime publishDate , int issue) : base(title, author, pages, stock, publishDate)
    {
        if (issue <= 0) throw new ArgumentOutOfRangeException(nameof(issue), "Issue must be positive.");
        Issue = issue;
    }

    public int Issue { get; }
    
}
