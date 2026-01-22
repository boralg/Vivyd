using System.Runtime.InteropServices;
using Vivyd.Loops;

namespace Vivyd.Windowing.WinForms;

public partial class WindowWinForms : IFrameSource
{
    [StructLayout(LayoutKind.Sequential)]
    struct MSG
    {
        public nint hwnd;
        public uint msg;
        public nint wParam;
        public nint lParam;
        public uint time;
        public Point p;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool PeekMessage(out MSG lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax, uint wRemoveMsg);

    [DllImport("user32.dll")]
    static extern int GetMessage(out MSG lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

    [DllImport("user32.dll")]
    static extern bool TranslateMessage([In] ref MSG lpMsg);

    [DllImport("user32.dll")]
    static extern bool DispatchMessage([In] ref MSG lpMsg);

    public bool NextFrame()
    {
        bool destroyed = false;

        while (PeekMessage(out MSG msg, (nint)0, 0, 0, 0))
        {
            if (GetMessage(out msg, (nint)0, 0, 0) == -1)
                throw new InvalidOperationException($"Win32 error: {Marshal.GetLastWin32Error()}");

            destroyed = msg.msg == 130; // User32.WindowMessage.WM_NCDESTROY;

            // relay message to winforms
            var message = new Message
                { 
                    HWnd = msg.hwnd,
                    LParam = msg.lParam,
                    Msg = (int)msg.msg,
                    WParam = msg.wParam
                };
            if (Application.FilterMessage(ref message)) continue;
            
            // if it has not been filtered, dispatch it to windows
            TranslateMessage(ref msg);
            DispatchMessage(ref msg);
        }

        return !destroyed && !Form.IsDisposed;
    }
}