using System;
using System.Collections.Generic;
using System.Text;

namespace weak1;


internal class Repository<T> : IRepository<T> where T : IEntity
{
    

    readonly Dictionary<int, T> _keyValues = new Dictionary<int, T>();
    private int _nextId = 1;
    public bool Delete(int id)
    {
        var item = GetById(id);
        if (item != null) { _keyValues.Remove(id); return true; }
        return false;
    }
    public bool Update(T item)
    {
        if (_keyValues.ContainsKey(item.Id))
        {
            _keyValues[item.Id] = item;
            return true;
        }
        return false;
    }
    

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Id != 0)
            throw new InvalidOperationException("Item already has an Id.");

        item.Id = _nextId++;
        _keyValues.Add(item.Id, item);
        //Console.WriteLine(item.Id);
    }
    public IEnumerable<T> GetAll() { return _keyValues.Values; }
    public T? GetById(int id)
    {
        if (_keyValues.TryGetValue(id, out T? item))
        {
            return item;
        }
        return default ;
    }
    
}
