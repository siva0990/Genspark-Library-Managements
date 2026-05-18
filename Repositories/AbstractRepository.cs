using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Repositories
{
    public abstract class AbstractRepository<K, T> : IRepository<K, T> where T : class
    {
        protected readonly LibraryContext _context;

        public AbstractRepository()
        {
            _context = new LibraryContext();
        }

        public T? this[K key]
        {
            get => Get(key);
        }

        public T Create(T item)
        {
            _context.Add(item);
            Console.WriteLine("Tracker: State before save - " + _context.Entry(item).State);
            _context.SaveChanges();
            Console.WriteLine("Tracker: State after save - " + _context.Entry(item).State);
            return item;
        }

        public T? Delete(K key)
        {
            var item = Get(key);
            if (item != null)
            {
                _context.Remove(item);
                _context.SaveChanges();
            }
            return item;
        }

        public abstract T? Get(K key);

        public virtual List<T>? GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T? Update(K key, T item)
        {
            var existing = Get(key);
            if (existing == null) throw new Exception("Item not found");
            
            _context.Update(item);
            Console.WriteLine("Tracker: State before update save - " + _context.Entry(item).State);
            _context.SaveChanges();
            Console.WriteLine("Tracker: State after update save - " + _context.Entry(item).State);
            return item;
        }
    }
}
