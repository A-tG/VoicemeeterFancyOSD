using MinHook;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Interop;
using TopmostApp.Interop;

namespace VoicemeeterOsdProgram.Helpers;

public static class BandHook
{
    [UnmanagedFunctionPointer(CallingConvention.Winapi, SetLastError = true)]
    delegate IntPtr CreateEx(int ex, IntPtr cls, IntPtr name, int style,
        int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr CreateWindowInBand(int ex, IntPtr cls, IntPtr name, int style,
        int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param, int band);

    static readonly HookEngine engine = new();
    static readonly CreateEx original;
    [ThreadStatic] static string marker;
    [ThreadStatic] static ZBandID band;

    static BandHook()
    {
        original = engine.CreateHook("user32.dll", "CreateWindowExW", new CreateEx(Detour));
    }

    static IntPtr Detour(int ex, IntPtr cls, IntPtr name, int style,
        int x, int y, int w, int h, 
        IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param)
    {
        if (marker != null && Marshal.PtrToStringUni(name) == marker)
        {
            marker = null;
            return CreateWindowInBand(ex, cls, name, style, x, y, w, h,
                                      parent, menu, inst, param, (int)band);
        }
        return original(ex, cls, name, style, x, y, w, h, parent, menu, inst, param);
    }

    public static void CreateInBand(this Window window, ZBandID zBand)
    {
        if (zBand == ZBandID.Default || zBand == ZBandID.Desktop) return;

        engine.EnableHooks();

        var title = window.Title;
        band = zBand;
        marker = window.Title = Guid.NewGuid().ToString();
        try 
        { 
            // creates window without showing
            new WindowInteropHelper(window).EnsureHandle(); 
        }
        finally 
        { 
            marker = null; 
            window.Title = title;
            engine.DisableHooks();
        }
    }
}
