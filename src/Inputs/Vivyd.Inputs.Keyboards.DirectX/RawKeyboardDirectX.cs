using SharpDX.DirectInput;
using Vivyd.Inputs.DirectX;
using Vivyd.Windowing;

namespace Vivyd.Inputs.Keyboards.DirectX;

public class RawKeyboardDirectX : IRawKeyboard, IBufferedInput
{
    public event Action<Key, bool>? KeyChanged;

    Keyboard keyboard;
    Key[] keyMappings = {
            Key.Unknown,
            Key.Escape,
            Key.D1,
            Key.D2,
            Key.D3,
            Key.D4,
            Key.D5,
            Key.D6,
            Key.D7,
            Key.D8,
            Key.D9,
            Key.D0,
            Key.Minus,
            Key.Equal,
            Key.Backspace,
            Key.Tab,
            Key.Q,
            Key.W,
            Key.E,
            Key.R,
            Key.T,
            Key.Y,
            Key.U,
            Key.I,
            Key.O,
            Key.P,
            Key.LeftBracket,
            Key.RightBracket,
            Key.Enter,
            Key.LeftControl,
            Key.A,
            Key.S,
            Key.D,
            Key.F,
            Key.G,
            Key.H,
            Key.J,
            Key.K,
            Key.L,
            Key.Semicolon,
            Key.Apostrophe,
            Key.GraveAccent,
            Key.LeftShift,
            Key.Backslash,
            Key.Z,
            Key.X,
            Key.C,
            Key.V,
            Key.B,
            Key.N,
            Key.M,
            Key.Comma,
            Key.Period,
            Key.Slash,
            Key.RightShift,
            Key.KpMultiply,
            Key.LeftAlt,
            Key.Space,
            Key.CapsLock,
            Key.F1,
            Key.F2,
            Key.F3,
            Key.F4,
            Key.F5,
            Key.F6,
            Key.F7,
            Key.F8,
            Key.F9,
            Key.F10,
            Key.NumLock,
            Key.ScrollLock,
            Key.Kp7,
            Key.Kp8,
            Key.Kp9,
            Key.KpSubtract,
            Key.Kp4,
            Key.Kp5,
            Key.Kp6,
            Key.KpAdd,
            Key.Kp1,
            Key.Kp2,
            Key.Kp3,
            Key.Kp0,
            Key.KpDecimal,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.Oem102,
            Key.F11,
            Key.F12,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.F13,
            Key.F14,
            Key.F15,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.Kana,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.AbntC1,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.Convert,
            Key.Unknown, //Padding
            Key.Unknown, //Key.NoConvert,
            Key.Unknown, //Padding
            Key.Unknown, //Key.Yen,
            Key.Unknown, //Key.AbntC2,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.KpEqual,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.PreviousTrack,
            Key.Unknown, //Key.AT,
            Key.Unknown, //Key.Colon,
            Key.Unknown, //Key.Underline,
            Key.Unknown, //Key.Kanji,
            Key.Unknown, //Key.Stop,
            Key.Unknown, //Key.AX,
            Key.Unknown, //Key.Unlabeled,
            Key.Unknown, //Padding
            Key.Unknown, //Key.NextTrack,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.KpEnter,
            Key.RightControl,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.Mute,
            Key.Unknown, //Key.Calculator,
            Key.Unknown, //Key.PlayPause,
            Key.Unknown, //Padding
            Key.Unknown, //Key.MediaStop,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.VolumeDown,
            Key.Unknown, //Padding
            Key.Unknown, //Key.VolumeUp,
            Key.Unknown, //Padding
            Key.Unknown, //Key.WebHome,
            Key.Unknown, //Key.NumberPadComma,
            Key.Unknown, //Padding
            Key.Unknown, //Key.Divide,
            Key.Unknown, //Padding
            Key.PrintScreen,
            Key.RightAlt,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Pause,
            Key.Unknown, //Padding
            Key.Home,
            Key.Up,
            Key.PageUp,
            Key.Unknown, //Padding
            Key.Left,
            Key.Unknown, //Padding
            Key.Right,
            Key.Unknown, //Padding
            Key.End,
            Key.Down,
            Key.PageDown,
            Key.Insert,
            Key.Delete,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Windows, //Key.LeftWindowsKey,
            Key.Windows, //Key.RightWindowsKey,
            Key.Unknown, //Key.Applications,
            Key.Unknown, //Key.Power,
            Key.Unknown, //Key.Sleep,
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Padding
            Key.Unknown, //Key.Wake,
            Key.Unknown, //Padding
            Key.Unknown, //Key.WebSearch,
            Key.Unknown, //Key.WebFavorites,
            Key.Unknown, //Key.WebRefresh,
            Key.Unknown, //Key.WebStop,
            Key.Unknown, //Key.WebForward,
            Key.Unknown, //Key.WebBack,
            Key.Unknown, //Key.MyComputer,
            Key.Unknown, //Key.Mail,
            Key.Unknown, //Key.MediaSelect
        };

    IWindow window;

    public RawKeyboardDirectX(InputDirectX input)
    {
        window = input.Window;
        keyboard = new(input.DirectInput);

        keyboard.Properties.BufferSize = 128;
        keyboard.Acquire();
    }

    public void Update()
    {
        keyboard.Poll();
        var data = keyboard.GetBufferedData();

        // stop emitting input when window is not active (to conform with silk/sdl2 behavior)
        if (!window.IsActive) return;

        foreach (var state in data)
            KeyChanged?.Invoke(keyMappings[(int)state.Key], state.IsPressed);
    }
}