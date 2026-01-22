namespace Vivyd.ECS;

public readonly partial struct Entity
{
    /// <summary>
    /// Gets two components of type <typeparamref name="T1"/> and <typeparamref name="T2"/>.
    /// </summary>
    public (T1?, T2?) Query<T1, T2>() where T1 : Component where T2 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id));
    }

    /// <summary>
    /// Gets three components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, and <typeparamref name="T3"/>.
    /// </summary>
    public (T1?, T2?, T3?) Query<T1, T2, T3>() where T1 : Component where T2 : Component where T3 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id), world.GetComponent<T3>(Id));
    }

    /// <summary>
    /// Gets four components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/>, and <typeparamref name="T4"/>.
    /// </summary>
    public (T1?, T2?, T3?, T4?) Query<T1, T2, T3, T4>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id), world.GetComponent<T3>(Id), world.GetComponent<T4>(Id));
    }

    /// <summary>
    /// Gets five components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/>, <typeparamref name="T4"/>, and <typeparamref name="T5"/>.
    /// </summary>
    public (T1?, T2?, T3?, T4?, T5?) Query<T1, T2, T3, T4, T5>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id), world.GetComponent<T3>(Id), world.GetComponent<T4>(Id), world.GetComponent<T5>(Id));
    }

    /// <summary>
    /// Gets two components of type <typeparamref name="T1"/> and <typeparamref name="T2"/>, assuming they exist.
    /// </summary>
    public (T1, T2) Get<T1, T2>() where T1 : Component where T2 : Component =>
        (Get<T1>(), Get<T2>());

    /// <summary>
    /// Gets three components of type <typeparamref name="T1"/>, <typeparamref name="T2"/> and <typeparamref name="T3"/>, assuming they exist.
    /// </summary>
    public (T1, T2, T3) Get<T1, T2, T3>() where T1 : Component where T2 : Component where T3 : Component =>
        (Get<T1>(), Get<T2>(), Get<T3>());

    /// <summary>
    /// Gets four components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/> and <typeparamref name="T4"/>, assuming they exist.
    /// </summary>
    public (T1, T2, T3, T4) Get<T1, T2, T3, T4>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component =>
        (Get<T1>(), Get<T2>(), Get<T3>(), Get<T4>());

    /// <summary>
    /// Gets five components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/>, <typeparamref name="T4"/> and <typeparamref name="T5"/>, assuming they exist.
    /// </summary>
    public (T1, T2, T3, T4, T5) Get<T1, T2, T3, T4, T5>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component =>
        (Get<T1>(), Get<T2>(), Get<T3>(), Get<T4>(), Get<T5>());


    /// <summary>
    /// Gets two components of type <typeparamref name="T1"/> and <typeparamref name="T2"/> of a With-view.
    /// </summary>
    public (T1?, T2?) Query<T1, T2>(With<T1, T2> with) where T1 : Component where T2 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id));
    }

    /// <summary>
    /// Gets three components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, and <typeparamref name="T3"/> of a With-view.
    /// </summary>
    public (T1?, T2?, T3?) Query<T1, T2, T3>(With<T1, T2, T3> with) where T1 : Component where T2 : Component where T3 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id), world.GetComponent<T3>(Id));
    }

    /// <summary>
    /// Gets four components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/>, and <typeparamref name="T4"/> of a With-view.
    /// </summary>
    public (T1?, T2?, T3?, T4?) Query<T1, T2, T3, T4>(With<T1, T2, T3, T4> with) where T1 : Component where T2 : Component where T3 : Component where T4 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id), world.GetComponent<T3>(Id), world.GetComponent<T4>(Id));
    }

    /// <summary>
    /// Gets five components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/>, <typeparamref name="T4"/>, and <typeparamref name="T5"/> of a With-view.
    /// </summary>
    public (T1?, T2?, T3?, T4?, T5?) Query<T1, T2, T3, T4, T5>(With<T1, T2, T3, T4, T5> with) where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component
    {
        if (!IsAlive()) return default;
        return (world.GetComponent<T1>(Id), world.GetComponent<T2>(Id), world.GetComponent<T3>(Id), world.GetComponent<T4>(Id), world.GetComponent<T5>(Id));
    }

    /// <summary>
    /// Gets two components of type <typeparamref name="T1"/> and <typeparamref name="T2"/> of a With-view, assuming they exist.
    /// </summary>
    public (T1, T2) Get<T1, T2>(With<T1, T2> with) where T1 : Component where T2 : Component =>
        (Get<T1>(), Get<T2>());

    /// <summary>
    /// Gets three components of type <typeparamref name="T1"/>, <typeparamref name="T2"/> and <typeparamref name="T3"/> of a With-view, assuming they exist.
    /// </summary>
    public (T1, T2, T3) Get<T1, T2, T3>(With<T1, T2, T3> with) where T1 : Component where T2 : Component where T3 : Component =>
        (Get<T1>(), Get<T2>(), Get<T3>());

    /// <summary>
    /// Gets four components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/> and <typeparamref name="T4"/> of a With-view, assuming they exist.
    /// </summary>
    public (T1, T2, T3, T4) Get<T1, T2, T3, T4>(With<T1, T2, T3, T4> with) where T1 : Component where T2 : Component where T3 : Component where T4 : Component =>
        (Get<T1>(), Get<T2>(), Get<T3>(), Get<T4>());

    /// <summary>
    /// Gets five components of type <typeparamref name="T1"/>, <typeparamref name="T2"/>, <typeparamref name="T3"/>, <typeparamref name="T4"/> and <typeparamref name="T5"/> of a With-view, assuming they exist.
    /// </summary>
    public (T1, T2, T3, T4, T5) Get<T1, T2, T3, T4, T5>(With<T1, T2, T3, T4, T5> with) where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component =>
        (Get<T1>(), Get<T2>(), Get<T3>(), Get<T4>(), Get<T5>());
}