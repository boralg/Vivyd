namespace Vivyd.Windowing.WinForms;

public class ScreenWinForms : IScreen
{
    //TODO: multiple screens (make this the rendering api's responsibility)
    public int Width => Screen.PrimaryScreen!.Bounds.Width;
    public int Height => Screen.PrimaryScreen!.Bounds.Height;
}