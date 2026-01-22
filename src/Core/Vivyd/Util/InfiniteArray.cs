using System.Collections;

namespace Vivyd;

/// <summary>
/// Represents a dynamic, infinitely expanding array of items, where items can be accessed and modified using an index.
/// </summary>
/// <typeparam name="T">The type of the items stored in the InfiniteArray.</typeparam>
public class InfiniteArray<T> : IEnumerable<T>
{
    /// <summary>
    /// The internal array used to store the items.
    /// </summary>
    T[] items;

    /// <summary>
    /// The index of the last element set in the InfiniteArray.
    /// </summary>
    public int LastElementAt { get; private set; }

    /// <summary>
    /// Initializes a new InfiniteArray.
    /// </summary>
    public InfiniteArray()
    {
        items = new T[4];
        LastElementAt = -1;
    }

    /// <summary>
    /// Initializes a new InfiniteArray with the specified starting capacity.
    /// </summary>
    /// <param name="startCapacity">The initial capacity of the InfiniteArray.</param>
    public InfiniteArray(int startCapacity)
    {
        items = new T[startCapacity];
        LastElementAt = -1;
    }

    /// <summary>
    /// Gets or sets the element at the specified index. The InfiniteArray will automatically expand if necessary.
    /// </summary>
    /// <param name="i">The zero-based index of the element to get or set.</param>
    /// <returns>The element at the specified index, or the default value if the element has not been set before.</returns>
    public T? this[int i]
    {
        get => i >= items.Length ? default : items[i];
        set
        {
            if (i >= items.Length)
            {
                int newLength = 2 * items.Length;
                while (i >= newLength)
                    newLength *= 2;

                T[] newItems = new T[newLength];
                items.CopyTo(newItems, 0);
                items = newItems;
            }

            items[i] = value!;
            if (LastElementAt < i) LastElementAt = i;
        }
    }

    /// <summary>
    /// Provides an enumerator to iterate through the InfiniteArray.
    /// </summary>
    struct Enumerator : IEnumerator<T>
    {
        readonly InfiniteArray<T> array;
        int index;

        public Enumerator(InfiniteArray<T> array)
        {
            this.array = array;
            index = -1;
        }

        public bool MoveNext()
        {
            index++;
            return index < array.LastElementAt;
        }

        public void Reset()
        {
            index = -1;
        }

        public readonly T Current => array[index]!;

        readonly object? IEnumerator.Current => Current;

        public void Dispose()
        { }
    }

    /// <summary>
    /// Returns an enumerator that iterates through the InfiniteArray.
    /// </summary>
    /// <returns>An enumerator for the InfiniteArray.</returns>
    public IEnumerator<T> GetEnumerator() => new Enumerator(this);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}