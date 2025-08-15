using System;
using System.Collections.Generic;
using System.Linq;

namespace Question2_HealthSystem.Repository
{
    public class Repository<T>
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item) => items.Add(item);

        public List<T> GetAll() => new List<T>(items);

        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);

        public bool Remove(Func<T, bool> predicate)
        {
            var found = items.FirstOrDefault(predicate);
            if (found is null) return false;
            return items.Remove(found);
        }
    }
}
