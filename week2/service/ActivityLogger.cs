using System;
using System.Collections.Generic;
using System.Text;

using week2.models;

namespace week2.service;

internal class ActivityLogger
{
    public ActivityLogger(LibraryService<LibraryItem> service)
    {
        ArgumentNullException.ThrowIfNull(service);
         service.ItemBorrowed += OnBorrowed;
         service.ItemReturned += OnReturned;
    }

    private void OnBorrowed(object? sender, ItemEventArgs e)
    {
        Console.WriteLine($"Borrowed: {e.Item.Title}");
    }

    private void OnReturned(object? sender, ItemEventArgs e)
    {
        Console.WriteLine($"Returned: {e.Item.Title}");
    }
}       

