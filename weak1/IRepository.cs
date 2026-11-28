using System;
using System.Collections.Generic;
using System.Text;

namespace weak1;


internal interface IRepository<T>where T : IEntity
{
    //four main methods
    void Add(T item);
    bool Delete(int id);
    bool Update(T item);
    IEnumerable<T> GetAll();
    
    //get by id
    T? GetById(int id);
}
