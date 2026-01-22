using Vivyd.Windowing;
using FormsCursor = System.Windows.Forms.Cursor;

namespace Vivyd.Inputs.Mice.DirectX;

public class RawCursorWinForms : IRawCursor, IBufferedInput
{
    public event Action<Int2>? Moved;

    IWindow window;

    Int2 position, prevPosition;

    bool wasInClientArea;
    bool isVisible;

    public RawCursorWinForms(IWindow window)
    {
        this.window = window;
        position = prevPosition = Position;

        wasInClientArea = IsInClientArea();
        isVisible = true;
    }

    public Int2 Position
    {
        get => position;
        set => FormsCursor.Position = (position = value).ToPoint();
    }

    public bool IsVisible
    {
        get => isVisible;
        set
        {
            isVisible = value;
            UpdateVisibility();
        }
    }

    public void Update()
    {
        position = FormsCursor.Position.ToInt2();

        if (prevPosition == position) return;

        // stop emitting input when window is not active (to conform with silk/sdl2 behavior)
        // position still has to be updated for proper hide/show functionality
        if (window.IsActive) Moved?.Invoke(position - prevPosition);
        prevPosition = position;

        bool isInClientArea = IsInClientArea();
        if (isInClientArea == wasInClientArea) return;
        
        UpdateVisibility();
        wasInClientArea = isInClientArea;
    }

    void UpdateVisibility()
    {
        if (isVisible)
        {
            CursorVisibility.Show();
            return;
        }

        // not visible, inside of client area
        if (IsInClientArea())
        {
            CursorVisibility.Hide();
            return;
        }

        // not visible, outside of client area
        CursorVisibility.Show();
    }

    bool IsInClientArea()
    {
        if (!window.IsActive) return false;

        var clientPos = window.ScreenToClient((Vector2)FormsCursor.Position.ToInt2());
        return clientPos.X >= 0 && clientPos.X < window.Width && clientPos.Y >= 0 && clientPos.Y < window.Height;
    }

    // addressing finicky behavior because the shows/hides are counted internally
    static class CursorVisibility
    {
        static bool isVisible = true;

        public static void Show()
        {
            if (isVisible) return;
            FormsCursor.Show();

            isVisible = true;
        }

        public static void Hide()
        {
            if (!isVisible) return;
            FormsCursor.Hide();

            isVisible = false;
        }
    }
}