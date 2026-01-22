using Vivyd.Graphics.SwapChains;

namespace Vivyd.Windowing.WinForms
{
    public partial class WindowWinForms : IWindow
    {
        public Form Form { get; }

        public WindowWinForms(string title, int width, int height, ISwapChainSource swapChainSource)
        {
            Form = new();
            Form.ClientSize = new(width, height);

            Form.Text = title;

            Form.SizeChanged += (_, _) => SizeChanged?.Invoke(Form.Width, Form.Height);

            SwapChain = swapChainSource.CreateSwapChain(Form.Handle, width, height);
            SizeChanged += SwapChain.Resize;

            Form.Show();
        }

        public Int2 Position
        {
            get => new(Form.Location.X, Form.Location.Y);
            set => Form.Location = new(value.X, value.Y);
        }

        public int Width => Form.ClientSize.Width;
        public int Height => Form.ClientSize.Height;

        public virtual bool IsFullscreen
        {
            get => SwapChain.IsFullscreen;
            set
            {
                if (SwapChain.IsFullscreen == value) return;
                SwapChain.IsFullscreen = value;
            }
        }

        public string Title
        {
            get => Form.Text;
            set => Form.Text = value;
        }

        public virtual bool IsActive
        {
            get => Form.Focused;
            set
            {
                if (value) Form.Focus();
                // no action to deactivate
            }
        }

        public virtual void Resize(int width, int height) => Form.ClientSize = new(width, height);
        public event Action<int, int>? SizeChanged;

        public virtual void Close() => Form.Close();

        public Vector2 ScreenToClient(Vector2 position)
        {
            var offset = Form.PointToClient(new Point(0, 0));
            return position + new Vector2(offset.X, offset.Y);
        }

        public Vector2 ClientToScreen(Vector2 position)
        {
            var offset = Form.PointToScreen(new Point(0, 0));
            return position + new Vector2(offset.X, offset.Y);
        }

        public ISwapChain SwapChain { get; }
    }
}