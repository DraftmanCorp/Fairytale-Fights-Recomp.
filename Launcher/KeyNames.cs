using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FairyTaleRecompLauncher
{
    /// <summary>Traduce i tasti di Windows nei nomi usati dalla configurazione di ReXGlue.</summary>
    public static class KeyNames
    {
        private static readonly Dictionary<Keys, string> Map = BuildMap();

        private static Dictionary<Keys, string> BuildMap()
        {
            Dictionary<Keys, string> m = new Dictionary<Keys, string>();
            for (char c = 'A'; c <= 'Z'; c++) m[(Keys)(int)c] = c.ToString();
            for (char c = '0'; c <= '9'; c++) m[(Keys)(int)c] = c.ToString();
            for (int i = 0; i <= 9; i++) m[(Keys)((int)Keys.NumPad0 + i)] = "Numpad" + i.ToString();
            for (int i = 1; i <= 24; i++) m[(Keys)((int)Keys.F1 + (i - 1))] = "F" + i.ToString();

            m[Keys.Escape] = "Escape";
            m[Keys.Return] = "Return";
            m[Keys.Space] = "Space";
            m[Keys.Tab] = "Tab";
            m[Keys.Back] = "Backspace";
            m[Keys.Delete] = "Delete";
            m[Keys.Insert] = "Insert";
            m[Keys.Home] = "Home";
            m[Keys.End] = "End";
            m[Keys.PageUp] = "PageUp";
            m[Keys.PageDown] = "PageDown";
            m[Keys.Left] = "Left";
            m[Keys.Right] = "Right";
            m[Keys.Up] = "Up";
            m[Keys.Down] = "Down";
            m[Keys.Oemtilde] = "Backtick";
            m[Keys.OemMinus] = "Minus";
            m[Keys.Oemplus] = "Plus";
            m[Keys.Oemcomma] = "Comma";
            m[Keys.OemPeriod] = "Period";
            m[Keys.OemSemicolon] = "Semicolon";
            m[Keys.OemQuestion] = "Slash";
            m[Keys.OemPipe] = "Backslash";
            m[Keys.OemOpenBrackets] = "LBracket";
            m[Keys.OemCloseBrackets] = "RBracket";
            m[Keys.OemQuotes] = "Quote";
            m[Keys.PrintScreen] = "PrintScreen";
            m[Keys.Pause] = "Pause";
            m[Keys.CapsLock] = "CapsLock";
            m[Keys.NumLock] = "NumLock";
            m[Keys.Scroll] = "ScrollLock";
            m[Keys.ShiftKey] = "Shift";
            m[Keys.LShiftKey] = "Shift";
            m[Keys.RShiftKey] = "Shift";
            m[Keys.ControlKey] = "Control";
            m[Keys.LControlKey] = "Control";
            m[Keys.RControlKey] = "Control";
            m[Keys.Menu] = "Alt";
            m[Keys.LMenu] = "Alt";
            m[Keys.RMenu] = "Alt";
            m[Keys.Add] = "NumpadPlus";
            m[Keys.Subtract] = "NumpadMinus";
            m[Keys.Multiply] = "NumpadStar";
            m[Keys.Divide] = "NumpadSlash";
            return m;
        }

        public static bool IsModifierKey(Keys key)
        {
            return key == Keys.ShiftKey || key == Keys.LShiftKey || key == Keys.RShiftKey
                || key == Keys.ControlKey || key == Keys.LControlKey || key == Keys.RControlKey
                || key == Keys.Menu || key == Keys.LMenu || key == Keys.RMenu;
        }

        /// <summary>Restituisce il testo del tasto premuto, con i modificatori tenuti premuti. Vuoto se sconosciuto.</summary>
        public static string FromKeyEventArgs(KeyEventArgs e)
        {
            Keys key = e.KeyCode;
            string name;
            if (!Map.TryGetValue(key, out name)) return "";
            if (IsModifierKey(key)) return name;
            string prefix = "";
            if (e.Shift) prefix += "Shift+";
            if (e.Control) prefix += "Ctrl+";
            if (e.Alt) prefix += "Alt+";
            return prefix + name;
        }

        /// <summary>Testo leggibile per mostrare una combinazione nella tabella.</summary>
        public static string Pretty(string settingValue)
        {
            if (string.IsNullOrEmpty(settingValue)) return "(nessun tasto)";
            string[] parts = settingValue.Split(',');
            List<string> names = new List<string>();
            foreach (string p in parts)
            {
                string t = p.Trim();
                if (t.Length > 0) names.Add(t);
            }
            if (names.Count == 0) return "(nessun tasto)";
            return string.Join(" / ", names.ToArray());
        }
    }
}
