using System.Collections;
using System.ComponentModel;

namespace Vivyd;

/// <summary>
/// Represents a dynamic, unordered collection of items, where items can be added, removed, and searched.
/// </summary>
/// <typeparam name="T">The type of the items stored in the Bag.</typeparam>
public class Bag<T> : IEnumerable<T>
{
    /// <summary>
    /// The internal array used to store the items.
    /// </summary>
    T[] items;

    /// <summary>
    /// Gets the number of elements in the Bag.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Initializes a new Bag with a default capacity of 4.
    /// </summary>
    public Bag() : this(4)
    { }

    /// <summary>
    /// Initializes a new Bag with the specified capacity.
    /// </summary>
    /// <param name="capacity">The initial capacity of the Bag.</param>
    public Bag(int capacity)
    {
        items = new T[capacity];
        Count = 0;
    }

    /// <summary>
    /// Initializes a new Bag with the elements from the specified collection.
    /// </summary>
    /// <param name="items">The collection whose elements are copied to the new Bag.</param>
    public Bag(IEnumerable<T> items)
    {
        this.items = items.ToArray();
        Count = this.items.Length;
    }

    /// <summary>
    /// Adds an item to the Bag.
    /// </summary>
    /// <param name="item">The item to add.</param>
    public void Add(T item)
    {
        if (items.Length == Count) GrowBy(Count);
        items[Count++] = item;
    }

    /// <summary>
    /// Determines whether the Bag contains a specific item.
    /// </summary>
    /// <param name="item">The item to locate in the Bag.</param>
    /// <returns>true if the item is found in the Bag; otherwise, false.</returns>
    public bool Contains(T item)
    {
        for (int i = 0; i < Count; i++)
            if (EqualityComparer<T>.Default.Equals(item, items[i]))
                return true;

        return false;
    }

    /// <summary>
    /// Removes the first occurrence of a specific item from the Bag.
    /// </summary>
    /// <param name="item">The item to remove from the Bag.</param>
    public void Remove(T item)
    {
        for (int i = 0; i < Count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(item, items[i]))
            {
                items[i] = items[--Count];
                break;
            }
        }
    }

    /// <summary>
    /// Removes the item at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the item to remove.</param>
    /// <returns>The removed item.</returns>
    public T RemoveAt(int index)
    {
        var t = items[index];
        items[index] = items[--Count];

        return t;
    }

    /// <summary>
    /// Removes and returns the last item in the Bag.
    /// </summary>
    /// <returns>The removed item.</returns>
    public T RemoveLast()
    {
        return items[--Count];
    }


    /// <summary>
    /// Increases the capacity of the Bag by the specified count.
    /// </summary>
    /// <param name="count">The number of elements to add to the capacity of the Bag.</param>
    void GrowBy(int count)
    {
        var newItems = new T[items.Length + count];
        items.CopyTo(newItems, 0);
        items = newItems;
    }

    /// <summary>
    /// Removes all items from the Bag.
    /// </summary>
    public void Clear() => Count = 0;

    /// <summary>
    /// Provides an enumerator to iterate through the Bag.
    /// </summary>
    struct Enumerator : IEnumerator<T>
    {
        readonly Bag<T> bag;
        int index;

        public Enumerator(Bag<T> bag)
        {
            this.bag = bag;
            index = -1;
        }

        public bool MoveNext()
        {
            index++;
            return index < bag.Count;
        }

        public void Reset()
        {
            index = -1;
        }

        public readonly T Current => bag[index];

        readonly object? IEnumerator.Current => Current;

        public void Dispose()
        { }
    }

    /// <summary>
    /// The element at the specified index.
    /// </summary>
    /// <param name="i">The zero-based index of the element to get or set.</param>
    /// <returns>The element at the specified index.</returns>
    public T this[int i]
    {
        get
        {
            if (i >= Count) throw new IndexOutOfRangeException();
            return items[i];
        }
        set
        {
            if (i >= Count) throw new IndexOutOfRangeException();
            items[i] = value;
        }
    }

    /// <summary>
    /// Returns an enumerator that iterates through the Bag.
    /// </summary>
    /// <returns>An enumerator for the Bag.</returns>
    public IEnumerator<T> GetEnumerator() => new Enumerator(this);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Defines an implicit conversion of a Bag object to a ReadOnlySpan object.
    /// </summary>
    /// <param name="bag">The Bag object to convert.</param>
    public static implicit operator ReadOnlySpan<T>(Bag<T> bag) => new(bag.items, 0, bag.Count);

    /// <summary>
    /// Gets the internal array of items. This member is not intended to be used directly from user code.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public T[] Array => items;
}