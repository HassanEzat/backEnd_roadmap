using System;
using System.Collections.Generic;
using System.Text;

namespace week2.data;

 interface IRepo<T> where T : IEnitiy
{
    void Add(T item);
    bool Delete(int id);
    bool Update(T item);
    IEnumerable<T> GetAll();

    //get by id
    T? GetById(int id);
    IEnumerable<T> GetByFilter(Func<T, bool> filter);
}
