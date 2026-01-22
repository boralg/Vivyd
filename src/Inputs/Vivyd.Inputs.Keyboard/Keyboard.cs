namespace Vivyd.Inputs.Keyboards;

/// <inheritdoc cref="IKeyboard"/>
public class Keyboard<T> : InterpretedInput<T>, IKeyboard where T : class, IRawKeyboard, IBufferedInput
{
    const int MAX_KEYS = 350;
    bool[] keysPressed, prevKeysPressed;

    Bag<KeyboardAction> actions;
    public ReadOnlySpan<KeyboardAction> Actions => actions;

    public event Action<Key>? KeyPressed;
    public event Action<Key>? KeyReleased;

    public Keyboard(T rawKeyboard) : base(rawKeyboard)
    {
        keysPressed = new bool[MAX_KEYS];
        prevKeysPressed = new bool[MAX_KEYS];

        actions = new(128); // buffer size of rawkeyboard

        rawKeyboard.KeyChanged += (key, pressed) =>
        {
            keysPressed[(int)key] = pressed;
            actions.Add(pressed ? new KeyPressAction(key) : new KeyReleaseAction(key));
        };
    }

    protected override void Flush()
    {
        for (int i = 0; i < MAX_KEYS; i++)
            prevKeysPressed[i] = keysPressed[i];

        actions.Clear();
    }

    protected override void EmitEvents()
    {
        foreach (var action in actions)
        {
            if (action is KeyPressAction kpa) KeyPressed?.Invoke(kpa.Key);
            else if (action is KeyReleaseAction kra) KeyReleased?.Invoke(kra.Key);
        }
    }

    public bool IsDown(Key key) => keysPressed[(int)key];
    public bool IsPressed(Key key) => keysPressed[(int)key] && !prevKeysPressed[(int)key];
    public bool IsReleased(Key key) => !keysPressed[(int)key] && prevKeysPressed[(int)key];
}