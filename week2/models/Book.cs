using System;
using System.Collections.Generic;
using System.Text;

namespace week2.models;

 internal class Book: LibraryItem
{
    public Book(string title, string author, int pages, int stock, DateTime publishDate) : base(title, author, pages, stock, publishDate) { }
}
