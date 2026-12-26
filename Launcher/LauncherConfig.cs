using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace FairyTaleRecompLauncher
{
    public class KeybindDef
    {
        public string Id;
        public string Setting;
        public string Label;
        public string Default;

        public KeybindDef(string id, string setting, string label, string def)
        {
            Id = id;
            Setting = setting;
            Label = label;
            Default = def;
        }
    }

    public static class LauncherPaths
    {
        public const string AppVersion = "0.2.3";
        public const string AppDisplayVersion = "0.2.3";
        public static readonly string LauncherDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
        public static readonly string RecompDir = Path.Combine(LauncherDir, "FairytaleFightsRecomp");
        public static readonly string ReleaseDir = Path.Combine(RecompDir, "out", "build", "win-amd64", "Release");
        public static readonly string BuiltExe = Path.Combine(ReleaseDir, "FairytaleFights.exe");
        public static readonly string GameExe = Path.Combine(ReleaseDir, "FairyTale Fight Recomp.exe");
        public static readonly string ConfigFile = Path.Combine(ReleaseDir, "FairytaleFights.toml");
        public static readonly string IniFile = Path.Combine(LauncherDir, "FairyTaleFightRecompLauncher.ini");
        public static readonly string BuildScript = Path.Combine(LauncherDir, "recomp-tools", "build.ps1");
        public static readonly string LauncherExeName = "FairyTale Fight Recomp Launcher.exe";
        public static readonly string LauncherExe = Path.Combine(LauncherDir, LauncherExeName);
        public static readonly string UserDir = Path.Combine(LauncherDir, "user");
        public static readonly string CacheDir = Path.Combine(UserDir, "cache");
    }

    public class LauncherConfig
    {
        public const string DefaultResolution = "1920x1080";

        public string GameFolder = "";
        public string SavesFolder = "";

        // Video
        public int WindowMode = 0; // 0 = fullscreen borderless, 1 = fullscreen exclusive, 2 = window
        public string Resolution = DefaultResolution;
        public bool Letterbox = true;

        // Prestazioni
        public string GpuDriver = "d3d12"; // d3d12 oppure vulkan
        public bool Vsync = true;
        public bool FpsLimitOn = false;
        public double FpsLimit = 60.0;
        public int ResScale = 1; // 1..4
        public int Aniso = 3; // -1 default gioco, 0 spento, 1..5 = 1x..16x
        public string Fxaa = "none"; // none, fxaa, fxaa_extreme
        public bool NativeMsaa = true;
        public bool AsyncShaders = true;
        public bool StoreShaders = true;
        public bool ShowStats = false;
        public bool HideCursor = true;
        public double CursorTimeout = 2.0;
        public string OverlayKey = "F4";
        public string PadCombo = "L3+R3"; // combinazione controller per l'overlay, vuota = disattivata

        // Input
        public bool MnkMode = true;
        public bool Vibration = true;
        public string InputDrivers = "xinput,sdl3"; // "xinput,sdl3" oppure "sdl3"
        public double LeftDeadzone = 0.0;
        public double RightDeadzone = 0.0;
        public Dictionary<string, string> Keybinds = new Dictionary<string, string>();

        // Altro
        public int Language = 1; // XLanguage: 1 EN, 3 DE, 4 FR, 5 ES, 6 IT
        public int LauncherLanguage = 0; // 0 IT, 1 EN, 2 DE, 3 FR, 4 ES
        public bool OldBuildPromptShown = false; // avviso "vecchia build" gia mostrato

        public static readonly KeybindDef[] KeybindDefs = new KeybindDef[]
        {
            new KeybindDef("a", "keybind_a", "A", "Semicolon,Space"),
            new KeybindDef("b", "keybind_b", "B", "Quote,Backspace"),
            new KeybindDef("x", "keybind_x", "X", "L"),
            new KeybindDef("y", "keybind_y", "Y", "P"),
            new KeybindDef("left_shoulder", "keybind_left_shoulder", "LB - spalla sinistra", "1"),
            new KeybindDef("right_shoulder", "keybind_right_shoulder", "RB - spalla destra", "3"),
            new KeybindDef("left_trigger", "keybind_left_trigger", "LT - grilletto sinistro", "Q,I"),
            new KeybindDef("right_trigger", "keybind_right_trigger", "RT - grilletto destro", "E,O"),
            new KeybindDef("lstick_press", "keybind_lstick_press", "L3 - pressione stick sinistro", "F"),
            new KeybindDef("rstick_press", "keybind_rstick_press", "R3 - pressione stick destro", "K"),
            new KeybindDef("back", "keybind_back", "Back / Select", "Z,Tab"),
            new KeybindDef("start", "keybind_start", "Start", "X,Return"),
            new KeybindDef("dpad_up", "keybind_dpad_up", "D-Pad Su", "Shift+Up"),
            new KeybindDef("dpad_down", "keybind_dpad_down", "D-Pad Giu", "Shift+Down"),
            new KeybindDef("dpad_left", "keybind_dpad_left", "D-Pad Sinistra", "Shift+Left"),
            new KeybindDef("dpad_right", "keybind_dpad_right", "D-Pad Destra", "Shift+Right"),
            new KeybindDef("lstick_up", "keybind_lstick_up", "Stick sinistro Su", "W"),
            new KeybindDef("lstick_down", "keybind_lstick_down", "Stick sinistro Giu", "S"),
            new KeybindDef("lstick_left", "keybind_lstick_left", "Stick sinistro Sinistra", "A"),
            new KeybindDef("lstick_right", "keybind_lstick_right", "Stick sinistro Destra", "D"),
            new KeybindDef("rstick_up", "keybind_rstick_up", "Stick destro Su", "Up"),
            new KeybindDef("rstick_down", "keybind_rstick_down", "Stick destro Giu", "Down"),
            new KeybindDef("rstick_left", "keybind_rstick_left", "Stick destro Sinistra", "Left"),
            new KeybindDef("rstick_right", "keybind_rstick_right", "Stick destro Destra", "Right"),
            new KeybindDef("guide", "keybind_guide", "Guida (Guide)", ""),
        };

        public static readonly int[] LanguageIds = new int[] { 1, 6, 4, 3, 5 };
        public static readonly string[] LanguageNames = new string[] { "English", "Italiano", "Francais", "Deutsch", "Espanol" };
        public static readonly string[] LanguageLabels = new string[] { "Inglese (English)", "Italiano", "Francese (Francais)", "Tedesco (Deutsch)", "Spagnolo (Espanol)" };

        public LauncherConfig()
        {
            ResetKeybinds();
        }

        public void ResetKeybinds()
        {
            Keybinds = new Dictionary<string, string>();
            foreach (KeybindDef d in KeybindDefs) Keybinds[d.Id] = d.Default;
        }

        public bool KeybindsAreDefault()
        {
            foreach (KeybindDef d in KeybindDefs)
            {
                string v;
                if (!Keybinds.TryGetValue(d.Id, out v)) return false;
                if (v != d.Default) return false;
            }
            return true;
        }

        public static LauncherConfig CreateDefault()
        {
            LauncherConfig c = new LauncherConfig();
            if (File.Exists(Path.Combine(LauncherPaths.LauncherDir, "default.xex")))
                c.GameFolder = LauncherPaths.LauncherDir;
            c.SavesFolder = ""; // vuoto = cartella user nella radice del launcher
            return c;
        }

        // ---- INI del launcher ----
        public static LauncherConfig Load()
        {
            LauncherConfig c = CreateDefault();
            if (!File.Exists(LauncherPaths.IniFile)) return c;
            try
            {
                string section = "";
                foreach (string raw in File.ReadAllLines(LauncherPaths.IniFile, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#")) continue;
                    if (line.StartsWith("[") && line.EndsWith("]"))
                    {
                        section = line.Substring(1, line.Length - 2).Trim().ToLowerInvariant();
                        continue;
                    }
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();
                    c.ApplyIni(section, key, val);
                }
            }
            catch { }
            // Migrazione: il vecchio default era nella cartella Release (percorso molto lungo).
            string oldReleaseUser = Path.Combine(LauncherPaths.ReleaseDir, "user");
            string oldSaves = Path.Combine(LauncherPaths.LauncherDir, "saves");
            if (string.Equals((c.SavesFolder ?? "").TrimEnd('\\'), oldReleaseUser.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)
                || string.Equals((c.SavesFolder ?? "").TrimEnd('\\'), oldSaves.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                c.SavesFolder = "";
            return c;
        }

        private void ApplyIni(string section, string key, string val)
        {
            switch (section)
            {
                case "gioco":
                    if (key == "gamefolder") GameFolder = val;
                    else if (key == "savesfolder") SavesFolder = val;
                    break;
                case "video":
                    if (key == "windowmode") WindowMode = ParseInt(val, WindowMode);
                    else if (key == "resolution") Resolution = val.Length > 0 ? val : DefaultResolution;
                    else if (key == "letterbox") Letterbox = ParseBool(val, Letterbox);
                    break;
                case "prestazioni":
                    if (key == "vsync") Vsync = ParseBool(val, Vsync);
                    else if (key == "fpslimiton") FpsLimitOn = ParseBool(val, FpsLimitOn);
                    else if (key == "fpslimit") FpsLimit = ParseDouble(val, FpsLimit);
                    else if (key == "resscale") ResScale = Clamp(ParseInt(val, ResScale), 1, 4);
                    else if (key == "aniso") Aniso = ParseInt(val, Aniso);
                    else if (key == "fxaa") Fxaa = val.Length > 0 ? val : "none";
                    else if (key == "nativemsaa") NativeMsaa = ParseBool(val, NativeMsaa);
                    else if (key == "asyncshaders") AsyncShaders = ParseBool(val, AsyncShaders);
                    else if (key == "storeshaders") StoreShaders = ParseBool(val, StoreShaders);
                    else if (key == "gpudriver") GpuDriver = val == "vulkan" ? "vulkan" : "d3d12";
                    else if (key == "showstats") ShowStats = ParseBool(val, ShowStats);
                    else if (key == "hidecursor") HideCursor = ParseBool(val, HideCursor);
                    else if (key == "cursortimeout") CursorTimeout = ParseDouble(val, CursorTimeout);
                    else if (key == "overlaykey") OverlayKey = val.Length > 0 ? val : "F4";
                    else if (key == "padcombo") PadCombo = val;
                    break;
                case "input":
                    if (key == "mnkmode") MnkMode = ParseBool(val, MnkMode);
                    else if (key == "vibration") Vibration = ParseBool(val, Vibration);
                    else if (key == "inputdrivers") InputDrivers = val.Length > 0 ? val : "sdl3";
                    else if (key == "leftdeadzone") LeftDeadzone = ParseDouble(val, LeftDeadzone);
                    else if (key == "rightdeadzone") RightDeadzone = ParseDouble(val, RightDeadzone);
                    else if (key.StartsWith("key_")) Keybinds[key.Substring(4)] = val;
                    break;
                case "altro":
                    if (key == "language") Language = ParseInt(val, Language);
                    else if (key == "launcherlanguage") LauncherLanguage = Clamp(ParseInt(val, LauncherLanguage), 0, 4);
                    else if (key == "oldbuildpromptshown") OldBuildPromptShown = ParseBool(val, OldBuildPromptShown);
                    break;
            }
        }

        public void SaveIni()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("; FairyTale Fight Recomp Launcher - impostazioni del launcher");
                sb.AppendLine("[Gioco]");
                sb.AppendLine("GameFolder=" + GameFolder);
                sb.AppendLine("SavesFolder=" + SavesFolder);
                sb.AppendLine("[Video]");
                sb.AppendLine("WindowMode=" + WindowMode);
                sb.AppendLine("Resolution=" + Resolution);
                sb.AppendLine("Letterbox=" + B(Letterbox));
                sb.AppendLine("[Prestazioni]");
                sb.AppendLine("Vsync=" + B(Vsync));
                sb.AppendLine("FpsLimitOn=" + B(FpsLimitOn));
                sb.AppendLine("FpsLimit=" + F(FpsLimit));
                sb.AppendLine("ResScale=" + ResScale);
                sb.AppendLine("Aniso=" + Aniso);
                sb.AppendLine("Fxaa=" + Fxaa);
                sb.AppendLine("NativeMsaa=" + B(NativeMsaa));
                sb.AppendLine("AsyncShaders=" + B(AsyncShaders));
                sb.AppendLine("StoreShaders=" + B(StoreShaders));
                sb.AppendLine("GpuDriver=" + GpuDriver);
                sb.AppendLine("ShowStats=" + B(ShowStats));
                sb.AppendLine("HideCursor=" + B(HideCursor));
                sb.AppendLine("CursorTimeout=" + F(CursorTimeout));
                sb.AppendLine("OverlayKey=" + OverlayKey);
                sb.AppendLine("PadCombo=" + PadCombo);
                sb.AppendLine("[Input]");
                sb.AppendLine("MnkMode=" + B(MnkMode));
                sb.AppendLine("Vibration=" + B(Vibration));
                sb.AppendLine("InputDrivers=" + InputDrivers);
                sb.AppendLine("LeftDeadzone=" + F(LeftDeadzone));
                sb.AppendLine("RightDeadzone=" + F(RightDeadzone));
                foreach (KeybindDef d in KeybindDefs)
                {
                    string v;
                    if (!Keybinds.TryGetValue(d.Id, out v)) v = d.Default;
                    sb.AppendLine("key_" + d.Id + "=" + v);
                }
                sb.AppendLine("[Altro]");
                sb.AppendLine("Language=" + Language);
                sb.AppendLine("LauncherLanguage=" + LauncherLanguage);
                sb.AppendLine("OldBuildPromptShown=" + B(OldBuildPromptShown));
                File.WriteAllText(LauncherPaths.IniFile, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }

        // ---- Configurazione del gioco (TOML) ----
        public string EffectiveSavesFolder
        {
            get { return string.IsNullOrEmpty(SavesFolder) ? LauncherPaths.UserDir : SavesFolder; }
        }

        public string BuildGameToml()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Generato da FairyTale Fight Recomp Launcher.");
            sb.AppendLine("# Questo file viene letto dal gioco all'avvio: modificalo dal launcher.");
            sb.AppendLine();
            sb.AppendLine("[app]");
            string saves = EffectiveSavesFolder;
            sb.AppendLine("user_root = " + Q(ToSlash(saves)));
            sb.AppendLine("cache_root = " + Q(ToSlash(Path.Combine(saves, "cache"))));
            sb.AppendLine();
            sb.AppendLine("[title]");
            if (!string.IsNullOrEmpty(GameFolder))
                sb.AppendLine("game_root = " + Q(ToSlash(GameFolder)));
            sb.AppendLine();
            sb.AppendLine("[ui]");
            sb.AppendLine("title = \"FairyTale Fight Recomp\"");
            sb.AppendLine("fullscreen = " + B(WindowMode != 2));
            sb.AppendLine("fullscreen_exclusive = " + B(WindowMode == 1));
            sb.AppendLine("resolution = " + Q(Resolution));
            sb.AppendLine("cursor_timeout = " + F(HideCursor ? Math.Max(0.5, CursorTimeout) : 0.0));
            sb.AppendLine();
            sb.AppendLine("[ui.bind]");
            sb.AppendLine("settings = \"\"");
            sb.AppendLine("player = " + Q(string.IsNullOrEmpty(OverlayKey) ? "F4" : OverlayKey));
            sb.AppendLine();
            sb.AppendLine("[gpu]");
            sb.AppendLine("driver = " + Q(GpuDriver));
            sb.AppendLine("vsync = " + B(Vsync));
            sb.AppendLine("frame_limit = " + F(FpsLimitOn ? FpsLimit : 0.0));
            sb.AppendLine("resolution_scale_x = " + ResScale);
            sb.AppendLine("resolution_scale_y = " + ResScale);
            sb.AppendLine("anisotropic_override = " + Aniso);
            sb.AppendLine();
            sb.AppendLine("[gpu.xenos]");
            sb.AppendLine("present_letterbox = " + B(Letterbox));
            sb.AppendLine("swap_post_effect = " + Q(Fxaa));
            sb.AppendLine("native_2x_msaa = " + B(NativeMsaa));
            sb.AppendLine("async_shader_compilation = " + B(AsyncShaders));
            sb.AppendLine("store_shaders = " + B(StoreShaders));
            sb.AppendLine();
            sb.AppendLine("[hid]");
            sb.AppendLine("drivers = " + Q(InputDrivers));
            sb.AppendLine("mnk_mode = " + B(MnkMode));
            sb.AppendLine("vibration = " + B(Vibration));
            sb.AppendLine("left_stick_deadzone = " + F(LeftDeadzone));
            sb.AppendLine("right_stick_deadzone = " + F(RightDeadzone));
            foreach (KeybindDef d in KeybindDefs)
            {
                string v;
                if (!Keybinds.TryGetValue(d.Id, out v)) v = d.Default;
                sb.AppendLine(d.Setting + " = " + Q(v ?? ""));
            }
            sb.AppendLine();
            sb.AppendLine("[overlay]");
            sb.AppendLine("show_stats = " + B(ShowStats));
            sb.AppendLine("pad_combo = " + Q(PadCombo ?? ""));
            sb.AppendLine();
            sb.AppendLine("[kernel]");
            sb.AppendLine("user_language = " + Language);
            return sb.ToString();
        }

        public void SaveGameConfig()
        {
            try
            {
                if (!Directory.Exists(LauncherPaths.ReleaseDir)) return;
                File.WriteAllText(LauncherPaths.ConfigFile, BuildGameToml(), new UTF8Encoding(false));
            }
            catch { }
        }

        public void SaveAll()
        {
            SaveIni();
            SaveGameConfig();
        }

        private static string B(bool b) { return b ? "true" : "false"; }
        private static string F(double d) { return d.ToString("0.0###", CultureInfo.InvariantCulture); }
        private static string Q(string s)
        {
            return "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
        private static string ToSlash(string p) { return (p ?? "").Replace('\\', '/'); }
        private static int ParseInt(string s, int fallback)
        {
            int v;
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : fallback;
        }
        private static double ParseDouble(string s, double fallback)
        {
            double v;
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : fallback;
        }
        private static bool ParseBool(string s, bool fallback)
        {
            if (s == "1" || s.ToLowerInvariant() == "true") return true;
            if (s == "0" || s.ToLowerInvariant() == "false") return false;
            return fallback;
        }
        private static int Clamp(int v, int lo, int hi) { return v < lo ? lo : (v > hi ? hi : v); }
    }
}
