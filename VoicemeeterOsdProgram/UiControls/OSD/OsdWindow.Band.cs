using MinHook;
using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using TopmostApp.Interop;

namespace VoicemeeterOsdProgram.UiControls.OSD;

public partial class OsdWindow
{
    [UnmanagedFunctionPointer(CallingConvention.Winapi, SetLastError = true)]
    delegate IntPtr CreateEx(int ex, IntPtr cls, IntPtr name, int style,
    int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr CreateWindowInBand(int ex, IntPtr cls, IntPtr name, int style,
        int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param, int band);

    private HookEngine m_engine;
    private CreateEx m_original;
    private ZBandID m_zband;
    private bool m_inBandCreated = false;

    private IntPtr Detour(int ex, IntPtr cls, IntPtr name, int style,
        int x, int y, int w, int h,
        IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param)
    {
        if (Marshal.PtrToStringUni(name) == Title)
        {
            return CreateWindowInBand(ex, cls, name, style, x, y, w, h,
                parent, menu, inst, param, (int)m_zband);
        }
        return m_original(ex, cls, name, style, x, y, w, h, parent, menu, inst, param);
    }

    public void CreateInBand(ZBandID zBand)
    {
        if (m_inBandCreated) return;

        if (zBand == ZBandID.Default || zBand == ZBandID.Desktop)
        {
            Logger?.Log($"Zband is {zBand}, {(int)zBand}. Standard window creation. Usual topmost functionality. Consider starting program with VoicemeeterFancyOsdHost.exe");
            return;
        }

        m_engine = new();
        m_original = m_engine.CreateHook("user32.dll", "CreateWindowExW", new CreateEx(Detour));
        m_engine.EnableHooks();

        m_zband = zBand;
        try
        {
            Logger?.Log($"Creating window '{Title}' with Zband: {zBand}, {(int)zBand}. Extended topmost functionality");
            // creates window without showing
            var hwnd = new WindowInteropHelper(this).EnsureHandle();
            m_inBandCreated = true;
            Logger?.Log($"Created {Title}' hwnd {hwnd}");
        }
        catch (Exception e)
        {
            Logger?.LogError($"Window creation result {e.Message}");
        }
        finally
        {
            m_engine.Dispose();
            m_engine = null;
        }
    }
}
