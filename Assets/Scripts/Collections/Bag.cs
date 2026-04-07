using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Collections
{
    public interface IBag
    {
        public void Remove(object item);
    }

    public class Bag<T> : IBag where T : class
    {
        private const int DefaultCapacity = 4;

        internal T[] _items;
        private int _count;
        private byte _lockCount;
        private ushort _pendingAddCount;
        private bool _hasPendingRemoves;

        public Bag() : this(DefaultCapacity) { }

        public Bag(int capacity)
        {
            if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = capacity > 0 ? new T[capacity] : Array.Empty<T>();
            _count = 0;
        }

        public int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _count;
        }

        public int Capacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _items.Length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(T item)
        {
            int totalUsed = _count + _pendingAddCount;
            if (totalUsed == _items.Length)
                Grow();

            if (_lockCount > 0)
            {
                _items[_count + _pendingAddCount] = item;
                _pendingAddCount++;
            }
            else
            {
                _items[_count++] = item;
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool AddOne(T item)
        {
            if (Contains(item)) return false;
            Add(item);
            return true;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index < 0) return false;

            if (_lockCount > 0)
            {
                _items[index] = null;
                _hasPendingRemoves = true;
            }
            else
            {
                RemoveAt(index);
            }

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(T item) => IndexOf(item) >= 0;

        void IBag.Remove(object item) => Remove((T)item);

        public void Clear()
        {
            if (_lockCount > 0)
                throw new InvalidOperationException("Cannot clear Bag during iteration.");

            int totalUsed = _count + _pendingAddCount;
            Array.Clear(_items, 0, totalUsed);
            _count = 0;
            _pendingAddCount = 0;
            _hasPendingRemoves = false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Enumerator GetEnumerator() => new Enumerator(this);

        private int IndexOf(T item)
        {
            var comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < _count; i++)
            {
                if (_items[i] != null && comparer.Equals(_items[i], item))
                    return i;
            }
            return -1;
        }

        private void RemoveAt(int index)
        {
            _count--;
            if (index < _count)
                _items[index] = _items[_count];
            _items[_count] = default;
        }

        private void Grow()
        {
            int totalUsed = _count + _pendingAddCount;
            int newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
            if (newCapacity < totalUsed + 1)
                newCapacity = totalUsed + 1;
            var newArray = new T[newCapacity];
            Array.Copy(_items, newArray, totalUsed);
            _items = newArray;
        }

        private void ProcessPending()
        {
            if (_hasPendingRemoves)
            {
                int dst = 0;
                for (int src = 0; src < _count; src++)
                {
                    if (_items[src] != null)
                    {
                        if (dst != src)
                            _items[dst] = _items[src];
                        dst++;
                    }
                }

                for (int i = dst; i < _count; i++)
                    _items[i] = default;

                if (_pendingAddCount > 0)
                {
                    Array.Copy(_items, _count, _items, dst, _pendingAddCount);
                    for (int i = dst + _pendingAddCount; i < _count + _pendingAddCount; i++)
                        _items[i] = default;
                }

                _count = dst + _pendingAddCount;
                _hasPendingRemoves = false;
            }
            else if (_pendingAddCount > 0)
            {
                _count += _pendingAddCount;
            }

            _pendingAddCount = 0;
        }

        public ref struct Enumerator
        {
            private readonly Bag<T> _bag;
            private readonly int _count;
            private int _index;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            internal Enumerator(Bag<T> bag)
            {
                _bag = bag;
                _count = bag._count;
                _index = -1;
                if (bag._lockCount == byte.MaxValue)
                    throw new InvalidOperationException("Too many nested iterations.");
                bag._lockCount++;
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool MoveNext()
            {
                while (++_index < _count)
                    if (_bag._items[_index] != null)
                        return true;
                return false;
            }

            public T Current
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => _bag._items[_index];
            }

            public void Dispose()
            {
                if (_bag == null) return;
                _bag._lockCount--;
                if (_bag._lockCount == 0 && (_bag._hasPendingRemoves || _bag._pendingAddCount > 0))
                    _bag.ProcessPending();
            }
        }
    }
}
