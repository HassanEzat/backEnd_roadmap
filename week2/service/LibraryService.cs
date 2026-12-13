using System;
using System.Collections.Generic;
using System.Text;

namespace week2.service;
using week2.data;
using week2.models;

delegate IEnumerable<LibraryItem> filters(Func<LibraryItem, bool> filter);
record LibraryStats(int count, int totalStock, double Average, int maxpages);
class LibraryService<T>
{
    private readonly IRepo<LibraryItem> _repo;
    private readonly Action<string>? _log;
    public event EventHandler<ItemEventArgs>? ItemBorrowed;
    public event EventHandler<ItemEventArgs>? ItemReturned;

    public LibraryService(IRepo<LibraryItem> repo)
    {
        ArgumentNullException.ThrowIfNull(repo, nameof(repo));
        _repo = repo;
    }
    public LibraryService(IRepo<LibraryItem> repo,Action<string>? log = null)
    {
        
        ArgumentNullException.ThrowIfNull(repo, nameof(repo));
        _repo = repo;
        _log = log;
    }

    public IEnumerable<LibraryItem> Search(Func<LibraryItem, bool> filter)
    {
         ArgumentNullException.ThrowIfNull(filter, nameof(filter));
        _log?.Invoke("Search called");
        return _repo.GetByFilter(filter);
    }

    public IEnumerable<LibraryItem> SearchByTitle(string title) {
        var res = _repo.GetByFilter(i => i.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        return res;
    }
    public List<LibraryItem> GetItemsMatching(Predicate<LibraryItem> match)
    {
        ArgumentNullException.ThrowIfNull(match);
        var list = _repo.GetAll().ToList();
        return list.FindAll(match);
    }
    public IEnumerable<LibraryItem> GetAvailable() {
    return _repo.GetByFilter(i => i.Stock > 0);
    }
    public IEnumerable<LibraryItem> GetSortedByTitle()
    {
        return _repo.GetAll().OrderBy(i => i.Title).ThenBy(i => i.PublishDate);
    }
    public Dictionary<string, int> CountByType() { 
    return  _repo.GetAll().GroupBy(i => i.GetType().Name)
        .Select(g => new { Type = g.Key, Count = g.Count() })
        .ToDictionary(g => g.Type, g => g.Count);
    }
    public LibraryStats GetStats() {
    var items = _repo.GetAll();
    var books= items.OfType<Book>();
    var count = items.Count();
    var totalStock = items.Sum(i => i.Stock);
    var Average = books.Average(b => b.Pages);
    var maxpages = items.Max(i => i.Pages);
    return new LibraryStats(count, totalStock, Average, maxpages);
    }
    public bool HasOutOfStock() => _repo.GetAll().Any(i => i.Stock == 0);
    public bool AreAllInStock() => _repo.GetAll().All(i => i.Stock > 0);

   public void Borrow(int id) {
    var item = _repo.GetById(id);
        if (item == null)
            throw new InvalidOperationException($"Item with id {id} not found.");
        item.Borrow();
        ItemBorrowed?.Invoke(this, new ItemEventArgs(item));
    }
    public void Return(int id)
    {
        var item = _repo.GetById(id);
        if (item == null)
            throw new InvalidOperationException($"Item with id {id} not found.");
        item.Return();
        ItemReturned?.Invoke(this, new ItemEventArgs(item));
    }
}
