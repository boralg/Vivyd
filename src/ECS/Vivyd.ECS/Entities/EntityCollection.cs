using System.Runtime.CompilerServices;

namespace Vivyd.ECS;

/// <summary>
/// A collection of Entity objects.
/// </summary>
public ref struct EntityCollection
{
    Entity[] entities;

    /// <summary>
    /// The number of entities in the collection.
    /// </summary>
    public int Length { get; }

    /// <summary>
    /// Initializes a new EntityCollection with the specified entities and length.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public EntityCollection(Entity[] entities, int length)
    {
        this.entities = entities;
        Length = length;
    }

    /// <summary>
    /// Initializes a new EntityCollection with the specified Bag of entities.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public EntityCollection(Bag<Entity> entities) : this(entities.Array, entities.Count)
    { }

    /// <summary>
    /// The entity at the specified index.
    /// </summary>
    public readonly Entity this[int i]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => entities[i];
    }

    /// <summary>
    /// Converts the collection to an array of entities.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Entity[] ToArray()
    {
        Entity[] array = new Entity[Length];
        entities.CopyTo(array, 0);

        return array;
    }

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    public readonly Enumerator GetEnumerator() => new(entities, Length);

    /// <summary>
    /// An enumerator for the EntityCollection.
    /// </summary>
    public ref struct Enumerator
    {
        readonly Entity[] entities;
        int length;
        int index;

        /// <summary>
        /// Initializes a new instance of the Enumerator struct with the specified entities and length.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Enumerator(Entity[] entities, int length)
        {
            this.entities = entities;
            this.length = length;
            index = -1;
        }

        /// <summary>
        /// Advances the enumerator to the next element of the collection.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool MoveNext()
        {
            index++;
            return index < length;
        }

        /// <summary>
        /// Sets the enumerator to its initial position, before the first element in the collection.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reset()
        {
            index = -1;
        }

        /// <summary>
        /// Gets the current element in the collection.
        /// </summary>
        public readonly Entity Current
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => entities[index];
        }

        /// <summary>
        /// Performs any cleanup needed when the enumerator is no longer in use.
        /// </summary>
        public void Dispose()
        { }
    }
}