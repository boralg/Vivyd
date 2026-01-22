using Vivyd.Windowing;

namespace Vivyd.Inputs.Mice;

/// <inheritdoc cref="ICursor"/>
public class Cursor<T> : InterpretedInput<T>, ICursor where T : class, IRawCursor, IBufferedInput
{
    Bag<CursorAction> actions;
    public ReadOnlySpan<CursorAction> Actions => actions;

    IWindow window;

    public Cursor(T rawCursor, IWindow window) : base(rawCursor)
    {
        this.window = window;

        actions = new();

        rawCursor.Moved += delta =>
        {
            Vector2 normalizedDelta = new((float)delta.X / window.Width, (float)delta.Y / window.Height);

            actions.Add(new CursorMoveAction(normalizedDelta));
            MoveDelta = normalizedDelta;
        };
    }

    protected override void Flush()
    {
        MoveDelta = Vector2.Zero;
        actions.Clear();
    }

    protected override void EmitEvents()
    {
        foreach (var action in actions)
        {
            if (action is CursorMoveAction cma) Moved?.Invoke(cma.Delta);
        }
    }

    public Vector2 Position
    {
        get
        {
            var absPosition = window.ScreenToClient((Vector2)RawInput.Position);
            return new(absPosition.X / window.Width, 1 - absPosition.Y / window.Height);
        }
        set
        {
            Vector2 absPosition = window.ClientToScreen(new(value.X * window.Width, value.Y * window.Height));
            // try not to lose a pixel
            RawInput.Position = new((int)MathF.Round(absPosition.X), (int)MathF.Round(absPosition.Y));
        } 
    }

    public event Action<Vector2>? Moved;

    public bool IsVisible
    {
        get => RawInput.IsVisible;
        set => RawInput.IsVisible = value;
    }

    public Vector2 MoveDelta { get; private set; }
}