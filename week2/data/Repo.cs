using System;
using System.Collections.Generic;
using System.Text;

namespace week2.data;

internal class Repo<T> : IRepo<T> where T : IEnitiy
{
    private int nextId = 1;
    readonly Dictionary<int, T> _data = new Dictionary<int, T>();
    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Id != 0)
            throw new InvalidOperationException("Item already has an Id.");

        item.Id = nextId++;
        _data.Add(item.Id, item);
    }

    public bool Delete(int id)
    {
        return _data.Remove(id);
    }

    public IEnumerable<T> GetAll()
    {
        return _data.Values;
    }

    public T? GetById(int id)
    {
        if (_data.TryGetValue(id, out T? item))
        {
            return item;
        }
        return default;
    }

    public bool Update(T item)
    {
        
        if (_data.ContainsKey(item.Id)&& item != null)
        {
            _data[item.Id] = item;
            return true;
        }
        return false;
    }
    public IEnumerable<T> GetByFilter(Func<T, bool> filter)
    {
        if (_data.Values == null || filter == null) {return Enumerable.Empty<T>();}
        var query = _data.Values.Where(filter);
        return query;
    }
}
