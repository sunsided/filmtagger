using System;
using System.Collections.Generic;
using FilmTagger.elements.@base;

namespace FilmTagger.managers
{
    /// <summary>
    /// Managemenent class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class Manager<T> where T: ElementWithId
    {
        /// <summary>
        /// The list of developers
        /// </summary>
        private readonly List<T> _list = new List<T>();

        /// <summary>
        /// The lock object
        /// </summary>
        private readonly object _lockObject = new object();

        /// <summary>
        /// The lock item.
        /// </summary>
        public object SyncRoot
        {
            get { return _lockObject; }
        }

        /// <summary>
        /// Clears the list
        /// </summary>
        public void Clear()
        {
            lock (_lockObject)
            {
                for (int i = 0; i < _list.Count; ++i )
                {
                    InternalIdManager.FreeId(_list[i]);
                }
                _list.Clear();
            }
        }

        /// <summary>
        /// Returns the number of items in the list
        /// </summary>
        public int Count
        {
            get { return _list.Count; }
        }

        /// <summary>
        /// Adds an element.
        /// </summary>
        /// <param name="element">The Element.</param>
        /// <returns></returns>
        public bool Add(T element)
        {
            lock (_lockObject)
            {
                if (_list.Contains(element)) return false;
                _list.Add(element);
                InternalIdManager.GetOrCreateId(element);
                return true;
            }
        }

        /// <summary>
        /// Removes an element.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <returns></returns>
        public bool Remove(T element)
        {
            lock (_lockObject)
            {
                if (!_list.Contains(element)) return false;
                _list.Remove(element);
                InternalIdManager.FreeId(element);
                return true;
            }
        }

        /// <summary>
        /// Gets the element
        /// </summary>
        /// <returns></returns>
        public T[] GetElements()
        {
            lock (_lockObject)
            {
                _list.Sort();
                return _list.ToArray();
            }
        }

        /// <summary>
        /// Gets the element
        /// </summary>
        /// <returns></returns>
        public T GetElementByIndex(int index)
        {
            lock (_lockObject)
            {
                if(index >= _list.Count) return null;
                _list.Sort();
                return _list[index];
            }
        }

        /// <summary>
        /// Checks if the given name exists in the current manager
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool NameExists(string name)
        {
#if DEBUG
            Type namedType = typeof(NamedElementWithId);
            if (!namedType.IsAssignableFrom(typeof(T))) throw new InvalidOperationException("This method is not allowed in the current manager.");
#endif
            lock (_lockObject)
            {
                for (int i = 0; i < _list.Count; ++i)
                {
                    NamedElementWithId element = _list[i] as NamedElementWithId;
                    if (element == null) continue;
                    if (element.NameEquals(name)) return true;
                }
            }
            return false;
        }
    }
}
