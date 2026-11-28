using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Xml.Linq;

namespace weak1;

abstract class LibraryItem: IBorrowable , IEntity
{
    
    public string Title {get;  }
    public bool IsBorrowed { get; private set; }
    public int Id { get; set; }

    protected LibraryItem(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title;
        
    }
    public virtual int LoanDays => 14;
    public void Borrow()
    {
        if (IsBorrowed) throw new InvalidOperationException("Item is already borrowed.");
        IsBorrowed = true;
    }
    public void Return()
    {
        if (!IsBorrowed) throw new InvalidOperationException("Item is already not borrowed.");
        IsBorrowed = false;
    }
    public abstract string Describe();
}