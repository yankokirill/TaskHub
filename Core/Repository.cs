using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskHub.Core
{
    // Репозиторий для хранения задач
    public class Repository<T> where T : class
    {
        private readonly List<T> _items = new();
        private int _nextId = 1;

        public IReadOnlyList<T> Items => _items.AsReadOnly();

        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public bool Remove(T item) => _items.Remove(item);

        public void Clear()
        {
            _items.Clear();
            _nextId = 1;
        }

        public int GenerateId() => _nextId++;

        public void SetNextId(int id) => _nextId = id;

        public int Count => _items.Count;

        public IEnumerable<T> Where(Func<T, bool> predicate) =>
            _items.Where(predicate);

        public T? FirstOrDefault(Func<T, bool> predicate) =>
            _items.FirstOrDefault(predicate);
    }
}
