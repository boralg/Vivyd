using Vivyd.Windowing;

namespace Vivyd.Inputs.Mice;

/// <inheritdoc cref="IMouse"/>
public class Mouse<T> : InterpretedInput<T>, IMouse where T : class, IRawMouse, IBufferedInput
{
    const int NUM_BUTTONS = 4;
    readonly bool[] buttonsPressed, prevButtonsPressed;

    Bag<MouseAction> actions;
    public ReadOnlySpan<MouseAction> Actions => actions;

    public event Action<Button>? ButtonPressed;
    public event Action<Button>? ButtonReleased;
    public event Action<Vector2>? Moved;
    public event Action<float>? Scrolled;

    public Vector2 MoveDelta { get; private set; }
    public float ScrollDelta { get; private set; }

    public Mouse(T rawMouse, IWindow window) : base(rawMouse)
    {
        buttonsPressed = new bool[NUM_BUTTONS];
        prevButtonsPressed = new bool[NUM_BUTTONS];

        actions = new();

        rawMouse.ButtonChanged += (button, pressed) =>
        {
            buttonsPressed[(int)button] = pressed;
            actions.Add(pressed ? new ButtonPressAction(button) : new ButtonReleaseAction(button));
        };
        rawMouse.Moved += delta =>
        {
            Vector2 windowDelta = new(delta.X / window.Width, delta.Y / window.Height);

            MoveDelta = windowDelta;
            actions.Add(new MouseMoveAction(windowDelta));
        };
        rawMouse.Scrolled += delta =>
        {
            float normalizedDelta = delta / 120f; // one notch of a mouse wheel is 120 by convention (touchpad and stuff can produce smaller)

            ScrollDelta = normalizedDelta;
            actions.Add(new MouseScrollAction(normalizedDelta));
        };
    }

    protected override void Flush()
    {
        for (int i = 0; i < NUM_BUTTONS; i++)
            prevButtonsPressed[i] = buttonsPressed[i];

        MoveDelta = Vector2.Zero;
        ScrollDelta = 0;

        actions.Clear();
    }

    protected override void EmitEvents()
    {
        foreach (var action in actions)
        {
            if (action is ButtonPressAction bpa) ButtonPressed?.Invoke(bpa.Button);
            else if (action is ButtonReleaseAction bra) ButtonReleased?.Invoke(bra.Button);
            else if (action is MouseMoveAction mma) Moved?.Invoke(mma.Delta);
            else if (action is MouseScrollAction msa) Scrolled?.Invoke(msa.Delta);
        }
    }

    public bool IsDown(Button button) => buttonsPressed[(int)button];
    public bool IsPressed(Button button) => buttonsPressed[(int)button] && !prevButtonsPressed[(int)button];
    public bool IsReleased(Button button) => !buttonsPressed[(int)button] && prevButtonsPressed[(int)button];
}