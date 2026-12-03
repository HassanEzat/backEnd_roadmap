using System;
using System.Collections.Generic;
using System.Text;

namespace week2.service;
using week2.data;
using week2.models;

class LibraryService<T> 
{
    private readonly IRepo<LibraryItem> _repo;
    public LibraryService(IRepo<LibraryItem> repo)
    {
        ArgumentNullException.ThrowIfNull(repo, nameof(repo));
        _repo = repo;
    }
    public IEnumerable<LibraryItem> SearchByTitle(string title) {
        var res = _repo.GetByFilter(i => i.Title.Contains(title));
        return res;
    }
    public IEnumerable<LibraryItem> GetAvailable() {
    return _repo.GetByFilter(i => i.Stock > 0);
    }
 }
