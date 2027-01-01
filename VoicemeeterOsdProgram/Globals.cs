using AtgDev.Utils;
using System;
using System.IO;
using TopmostApp.Helpers;
using VoicemeeterOsdProgram.Core;
using VoicemeeterOsdProgram.Factories;
using VoicemeeterOsdProgram.Options;

namespace VoicemeeterOsdProgram;

public static class Globals
{
    public static readonly AutostartManager autostartManager = UtilsFactory.GetAutostartManager();
    public static readonly Logger Logger = UtilsFactory.GetLogger();
    public static readonly string FullscreenAppsListFile = Path.Combine(OptionsStorage.ConfigFolder, "detect_apps.txt");

    public static bool IsPortable => !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".installed"));

    public static string UserDataPath
    {
        get
        {
            if (IsPortable) return AppDomain.CurrentDomain.BaseDirectory;

            var name = "VoicemeeterFancyOSD";
#if DEBUG
            name += "_DEBUG";
#endif
            var p = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), name);
            // program probably should crash if in non-portable mode cant access folder in appdata
            return Directory.CreateDirectory(p).FullName;
        }
    }

    public static class Osd
    {
        public static readonly FullscreenAppsWatcher fullscreenAppsWatcher = UtilsFactory.GetFullscreenAppsWatcher();
        public static readonly ScreenProvider screenProvider = UtilsFactory.GetOsdScreenProvider();
        public static readonly ScrWorkingAreaProvider workingAreaProvider = new(screenProvider);
    }
}
