using System;
using System.Collections.Generic;
using System.Text;

using week2.models;

namespace week2.service;

internal class ItemEventArgs
{
    public LibraryItem Item { get; }
    public ItemEventArgs(LibraryItem item)
    {
        Item = item;
    }
}
