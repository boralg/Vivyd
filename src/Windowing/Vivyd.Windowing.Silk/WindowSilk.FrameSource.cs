using Vivyd.Loops;

namespace Vivyd.Windowing.Silk;

public partial class WindowSilk : IFrameSource
{
    public bool NextFrame()
    {
        if (sWindow.IsClosing)
        {
            sWindow.Reset();
            return false;
        }

        sWindow.DoEvents();

        return true;
    }
}