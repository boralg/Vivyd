using Silk.NET.Maths;
using Silk.NET.Windowing;
using Vivyd.Graphics.SwapChains;
using ISWindow = Silk.NET.Windowing.IWindow;

namespace Vivyd.Windowing.Silk;

public partial class WindowSilk : IWindow
{
    ISWindow sWindow;
    bool isFocused;

    public WindowSilk(string title, int width, int height, ISwapChainSource swapChainSource)
    {
        WindowOptions windowOptions = new(true, 
            new Vector2D<int>(50, 50),
            new Vector2D<int>(width, height),
            0.0, 0.0,
            GraphicsAPI.None, title,
            WindowState.Normal, WindowBorder.Resizable,
            false, false,
            VideoMode.Default);

        sWindow = Window.Create(windowOptions);

        prevState = WindowState.Normal;
        sWindow.StateChanged += s =>
        {
            if (s != WindowState.Fullscreen) prevState = s;
        };

        sWindow.Resize += size => SizeChanged?.Invoke(size.X, size.Y);

        sWindow.Initialize();
        isFocused = true;

        // TODO: more platform support
        SwapChain = swapChainSource.CreateSwapChain(sWindow.Native!.Win32!.Value.Hwnd, width, height);
        SizeChanged += SwapChain.Resize;

        sWindow.FocusChanged += focused => isFocused = focused;
    }

    public Int2 Position
    {
        get
        {
            var pos = sWindow.Position;
            return new(pos.X, pos.Y);
        }
        set => sWindow.Position = new(value.X, value.Y);
    }

    public int Width => sWindow.Size.X;
    public int Height => sWindow.Size.Y;

    public void Resize(int width, int height) => sWindow.Size = new(width, height);

    //TODO
    public bool IsActive
    {
        get => isFocused;
        set => throw new NotImplementedException(); // TODO: cannot see a clear way to do this
    }

    WindowState prevState;
    public bool IsFullscreen
    {
        get => sWindow.WindowState == WindowState.Fullscreen;
        set
        {
            if (value && sWindow.WindowState != WindowState.Fullscreen)
            {
                sWindow.WindowState = WindowState.Fullscreen;
                //SwapChain.IsFullscreen = true;
                return;
            }

            if (!value && sWindow.WindowState == WindowState.Fullscreen)
            {
                //SwapChain.IsFullscreen = false;
                sWindow.WindowState = prevState;
            }
        }
    }

    public string Title
    {
        get => sWindow.Title;
        set => sWindow.Title = value;
    }

    public event Action<int, int>? SizeChanged;

    public void Close() => sWindow.Close();

    public Vector2 ScreenToClient(Vector2 position)
    {
        var offset = sWindow.PointToClient(Vector2D<int>.Zero);
        return position + new Vector2(offset.X, offset.Y);
    }

    public Vector2 ClientToScreen(Vector2 position)
    {
        var offset = sWindow.PointToScreen(Vector2D<int>.Zero);
        return position + new Vector2(offset.X, offset.Y);
    }

    public ISwapChain SwapChain { get; }
}