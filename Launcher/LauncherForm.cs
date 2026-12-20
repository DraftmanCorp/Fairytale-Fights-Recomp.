using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace FairyTaleRecompLauncher
{
    public static class Skin
    {
        public static Image Bg;
        public static Image[] Sidebar = new Image[4];
        public static Image[] SidebarPressed = new Image[4];
        public static Image CloseBtn;
        public static Image CloseBtnHover;
        public static Image ToggleActive;
        public static Image ToggleInactive;
        public static FontFamily Norwester;
        public static Icon AppIcon;
        public static Cursor MouseCursor;

        public static Font Font(float size, FontStyle style = FontStyle.Regular)
        {
            if (Norwester != null)
            {
                try
                {
                    if (Norwester.IsStyleAvailable(style)) return new Font(Norwester, size, style);
                }
                catch { }
                // Su Windows 10 lo stile Bold puo non essere disponibile: usa il font normale.
                try { return new Font(Norwester, size, FontStyle.Regular); } catch { }
            }
            return new Font("Segoe UI", size, style);
        }

        public static void Load()
        {
            Bg = LoadImage("bg.png");
            for (int i = 0; i < 4; i++)
            {
                Sidebar[i] = LoadImage("pulsante_" + (i + 1) + ".png");
                SidebarPressed[i] = LoadImage("pulsante_" + (i + 1) + "_pressed.png");
            }
            CloseBtn = LoadImage("pulsante_chiudi.png");
            CloseBtnHover = LoadImage("pulsante_chiudi_hover.png");
            ToggleActive = LoadImage("toggle_active.png");
            ToggleInactive = LoadImage("toggle_inactive.png");
            AppIcon = LoadIcon("icon.ico");
            MouseCursor = CreateCursorFromImage("cursor.png", 32);
            LoadFont("norwester.ttf");
            if (Norwester == null) LoadFont("norwester.otf");
        }

        private static readonly List<IntPtr> FontMemory = new List<IntPtr>();
        private static readonly List<string> FontTempFiles = new List<string>();
        private static PrivateFontCollection FontCollection;

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern int AddFontResourceEx(string file, uint fl, IntPtr pdv);

        private static bool TryAddFontFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return false;
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile(path);
                if (pfc.Families.Length > 0)
                {
                    Norwester = pfc.Families[0];
                    FontCollection = pfc;
                    return true;
                }
            }
            catch { }
            return false;
        }

        private static void LoadFont(string name)
        {
            try
            {
                byte[] data = null;
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(name))
                {
                    if (s != null)
                    {
                        data = new byte[s.Length];
                        int off = 0;
                        while (off < data.Length)
                        {
                            int n = s.Read(data, off, data.Length - off);
                            if (n <= 0) break;
                            off += n;
                        }
                    }
                }
                if (data != null)
                {
                    // AddMemoryFont: tenere la memoria valida per tutta la durata del processo.
                    try
                    {
                        IntPtr ptr = Marshal.AllocCoTaskMem(data.Length);
                        Marshal.Copy(data, 0, ptr, data.Length);
                        FontMemory.Add(ptr);
                        PrivateFontCollection pfc = new PrivateFontCollection();
                        pfc.AddMemoryFont(ptr, data.Length);
                        if (pfc.Families.Length > 0)
                        {
                            Norwester = pfc.Families[0];
                            FontCollection = pfc;
                            return;
                        }
                    }
                    catch { }
                    // Fallback: estrarre su file temporaneo e usare AddFontFile.
                    try
                    {
                        string tmp = Path.Combine(Path.GetTempPath(), "norwester_" + Process.GetCurrentProcess().Id + Path.GetExtension(name));
                        File.WriteAllBytes(tmp, data);
                        FontTempFiles.Add(tmp);
                        if (TryAddFontFile(tmp)) return;
                        // Ultimo fallback: GDI (font privato del processo).
                        if (AddFontResourceEx(tmp, 0x10, IntPtr.Zero) > 0)
                        {
                            try { Norwester = new FontFamily("Norwester"); return; } catch { }
                        }
                    }
                    catch { }
                }
                string dir = AppDomain.CurrentDomain.BaseDirectory;
                foreach (string path in new string[] { Path.Combine(dir, "assets", name), Path.Combine(dir, name) })
                {
                    if (TryAddFontFile(path)) return;
                    try
                    {
                        if (AddFontResourceEx(path, 0x10, IntPtr.Zero) > 0)
                        {
                            try { Norwester = new FontFamily("Norwester"); return; } catch { }
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ICONINFO
        {
            public bool fIcon;
            public int xHotspot;
            public int yHotspot;
            public IntPtr hbmMask;
            public IntPtr hbmColor;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr CreateIconIndirect(ref ICONINFO piconinfo);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        // Cursore personalizzato da cursor.png (ridimensionato a size x size).
        private static Cursor CreateCursorFromImage(string name, int size)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                Stream s = asm.GetManifestResourceStream(name);
                if (s == null) return Cursors.Default;
                Image img;
                using (s)
                    img = Image.FromStream(s);
                using (img)
                using (Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.Transparent);
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(img, new Rectangle(0, 0, size, size));
                    }
                    // hotspot = primo pixel non trasparente (punta del cursore)
                    int hx = 0, hy = 0;
                    bool found = false;
                    for (int y = 0; y < size && !found; y++)
                        for (int x = 0; x < size; x++)
                            if (bmp.GetPixel(x, y).A > 10) { hx = x; hy = y; found = true; break; }
                    using (Bitmap mask = new Bitmap(size, size, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics gm = Graphics.FromImage(mask))
                            gm.Clear(Color.Black);
                        ICONINFO info = new ICONINFO();
                        info.fIcon = false;
                        info.xHotspot = hx;
                        info.yHotspot = hy;
                        info.hbmMask = mask.GetHbitmap();
                        info.hbmColor = bmp.GetHbitmap();
                        IntPtr hCur = CreateIconIndirect(ref info);
                        DeleteObject(info.hbmMask);
                        DeleteObject(info.hbmColor);
                        if (hCur != IntPtr.Zero) return new Cursor(hCur);
                    }
                }
            }
            catch { }
            return Cursors.Default;
        }

        private static Icon LoadIcon(string name)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                Stream s = asm.GetManifestResourceStream(name);
                if (s == null) return null;
                using (s)
                {
                    Icon ic = new Icon(s);
                    return new Icon(ic, SystemInformation.IconSize);
                }
            }
            catch { return null; }
        }

        private static Image LoadImage(string name)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                Stream s = asm.GetManifestResourceStream(name);
                if (s == null) return null;
                using (s)
                {
                    Image img = Image.FromStream(s);
                    return new Bitmap(img);
                }
            }
            catch { return null; }
        }
    }

    // Disegno condiviso: freccia gialla stondata che rimbalza.
    public static class Art
    {
        public static void DrawBounceArrow(Graphics g, float x, float y, float size, int phase)
        {
            float off = (float)Math.Sin(phase * 0.45) * (size * 0.28f);
            x += off;
            PointF[] pts = new PointF[]
            {
                new PointF(x - size * 0.20f, y - size * 0.55f),
                new PointF(x + size * 0.25f, y),
                new PointF(x - size * 0.20f, y + size * 0.55f)
            };
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen shadow = new Pen(Color.FromArgb(200, 60, 38, 0), size * 0.52f))
            {
                shadow.LineJoin = LineJoin.Round; shadow.StartCap = LineCap.Round; shadow.EndCap = LineCap.Round;
                g.DrawLines(shadow, pts);
            }
            using (Pen pen = new Pen(Color.FromArgb(255, 255, 212, 64), size * 0.32f))
            {
                pen.LineJoin = LineJoin.Round; pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                g.DrawLines(pen, pts);
            }
            using (Pen shine = new Pen(Color.FromArgb(200, 255, 250, 200), size * 0.10f))
            {
                shine.LineJoin = LineJoin.Round; shine.StartCap = LineCap.Round; shine.EndCap = LineCap.Round;
                g.DrawLines(shine, pts);
            }
        }
    }

    public class WoodButton : Control
    {
        private bool hover = false;
        private bool pressed = false;
        private bool selected = false;
        public Image NormalImage;
        public Image PressedImage;

        public bool Selected
        {
            get { return selected; }
            set { if (selected != value) { selected = value; Invalidate(); } }
        }

        public WoodButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Skin.MouseCursor != null ? Skin.MouseCursor : Cursors.Default;
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Image normal = NormalImage != null ? NormalImage : Skin.Sidebar[0];
            Image pressedImg = PressedImage != null ? PressedImage : (Skin.SidebarPressed.Length > 0 ? Skin.SidebarPressed[0] : normal);
            Image img = (selected || pressed || hover) ? pressedImg : normal;
            if (img != null)
            {
                g.DrawImage(img, new Rectangle(0, 0, Width, Height));
            }
            else
            {
                using (SolidBrush b = new SolidBrush(selected ? Color.FromArgb(90, 90, 90) : Color.FromArgb(32, 32, 32)))
                    g.FillEllipse(b, 0, 0, Width, Height);
            }
        }
    }

    // Pulsante stile vetro: angoli stondati, riflesso chiaro sopra, hover e premuto.
    public class GlassButton : Control
    {
        private bool hover = false;
        private bool pressed = false;
        private Color baseColor;
        private Color hoverColor;

        public Color BaseColor { get { return baseColor; } set { baseColor = value; Invalidate(); } }
        public Color HoverColor { get { return hoverColor; } set { hoverColor = value; Invalidate(); } }

        public GlassButton() : this(Color.FromArgb(0x5a, 0x5a, 0x5a), Color.FromArgb(0x2a, 0x2a, 0x2a), true) { }
        public GlassButton(Color back, Color hoverCol, bool arrow)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            baseColor = back;
            hoverColor = hoverCol;
            Cursor = Skin.MouseCursor != null ? Skin.MouseCursor : Cursors.Default;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            ForeColor = Color.White;
        }

        protected override void OnMouseEnter(EventArgs e) { if (Enabled) { hover = true; Invalidate(); } base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (Enabled && e.Button == MouseButtons.Left) { pressed = true; Focus(); Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { if (!Enabled) { hover = false; pressed = false; } Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (Enabled && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)) { OnClick(EventArgs.Empty); e.Handled = true; } base.OnKeyDown(e); }

        private static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb(a.A, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int yOff = pressed ? 1 : 0;
            Rectangle r = new Rectangle(1, yOff + 1, Width - 2, Height - 2 - yOff);
            if (r.Width < 4 || r.Height < 4) return;
            int radius = Math.Max(4, r.Height / 2); // 50% -> pillola tonda

            Color col = !Enabled ? Mix(baseColor, Color.FromArgb(80, 80, 80), 0.65f)
                        : (hover || pressed) ? hoverColor : baseColor;

            using (GraphicsPath path = RoundRectPath(r, radius))
            {
                using (SolidBrush sb = new SolidBrush(col))
                    g.FillPath(sb, path);
            }

            Rectangle textRect = new Rectangle(0, yOff, Width, Height);
            Color tc = Enabled ? ForeColor : Mix(ForeColor, Color.Gray, 0.5f);
            TextRenderer.DrawText(g, Text, Font, textRect, tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath RoundRectPath(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    public class ToggleSwitch : Control
    {
        private bool _checked = false;
        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
                    Invalidate();
                }
            }
        }
        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Skin.MouseCursor != null ? Skin.MouseCursor : Cursors.Default;
            Size = new Size(57, 33);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            if (Parent != null) Parent.Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnClick(EventArgs e)
        {
            if (!Enabled) return;
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Image img = Checked ? Skin.ToggleActive : Skin.ToggleInactive;
            if (img != null)
            {
                if (!Enabled)
                {
                    // Disegna semitrasparente
                    ColorMatrix cm = new ColorMatrix();
                    cm.Matrix33 = 0.4f;
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm);
                        g.DrawImage(img, new Rectangle(0, 0, Width, Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                else
                {
                    g.DrawImage(img, new Rectangle(0, 0, Width, Height));
                }
            }
            else
            {
                using (SolidBrush b = new SolidBrush(Checked ? Color.FromArgb(70, 219, 17) : Color.FromArgb(90, 90, 90)))
                    g.FillRectangle(b, 0, 0, Width, Height);
            }
        }
    }

        public class DarkComboBox : ComboBox
    {
        public int TextYOffset = 0;
        public DarkComboBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            ForeColor = Color.White;
            FlatStyle = FlatStyle.Flat;
            DrawMode = DrawMode.OwnerDrawFixed;
            IntegralHeight = false;
            ItemHeight = 24;
            DropDownHeight = 240;
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            if (Parent != null) Parent.Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color bg = Enabled ? BackColor : Color.FromArgb(0x22, 0x22, 0x22);
            Color fg = Enabled ? ForeColor : Color.FromArgb(0x7a, 0x7a, 0x7a);
            e.Graphics.Clear(bg);
            using (SolidBrush b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, ClientRectangle);
            string text = (SelectedItem != null) ? SelectedItem.ToString() : Text;
            if (!string.IsNullOrEmpty(text))
            {
                TextRenderer.DrawText(e.Graphics, text, Font, new Rectangle(7, TextYOffset, Width - 24, Height), fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            // freccia dropdown
            int ax = Width - 16;
            int ay = Height / 2 - 2;
            using (Pen pen = new Pen(fg, 1.5f))
            {
                e.Graphics.DrawLine(pen, ax, ay, ax + 6, ay);
                e.Graphics.DrawLine(pen, ax + 6, ay, ax + 3, ay + 4);
                e.Graphics.DrawLine(pen, ax, ay, ax + 3, ay + 4);
            }
        }

        protected override void OnDropDown(EventArgs e)
        {
            // ensure list items painted dark
            base.OnDropDown(e);
        }
    }

    // Etichetta con piu parti di testo, alcune in grassetto.
    public class RunLabel : Control
    {
        private readonly List<KeyValuePair<string, bool>> runs = new List<KeyValuePair<string, bool>>();
        private const TextFormatFlags Flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;

        public RunLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9.5f);
            ForeColor = Color.White;
            Height = 20;
        }

        public void AddRun(string text, bool bold)
        {
            runs.Add(new KeyValuePair<string, bool>(text, bold));
            Measure();
        }

        private Font RunFont(bool bold)
        {
            return bold ? new Font(Font, FontStyle.Bold) : Font;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct GdiSize { public int cx; public int cy; }
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern bool GetTextExtentPoint32(IntPtr hdc, string s, int len, out GdiSize sz);
        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr obj);

        // Larghezza reale del testo GDI (la stessa usata da TextRenderer.DrawText).
        private static int MeasureRunWidth(string text, Font font)
        {
            using (Bitmap bmp = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                IntPtr hdc = g.GetHdc();
                IntPtr hfont = IntPtr.Zero;
                IntPtr old = IntPtr.Zero;
                try
                {
                    hfont = font.ToHfont();
                    old = SelectObject(hdc, hfont);
                    GdiSize sz;
                    if (GetTextExtentPoint32(hdc, text, text.Length, out sz)) return sz.cx;
                    return 0;
                }
                finally
                {
                    if (hfont != IntPtr.Zero)
                    {
                        if (old != IntPtr.Zero) SelectObject(hdc, old);
                        DeleteObject(hfont);
                    }
                    g.ReleaseHdc(hdc);
                }
            }
        }

        private void Measure()
        {
            int w = 0;
            foreach (KeyValuePair<string, bool> run in runs)
            {
                Font f = RunFont(run.Value);
                w += MeasureRunWidth(run.Key, f);
                if (run.Value) f.Dispose();
            }
            Width = w;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int x = 0;
            int y = (Height - Font.Height) / 2;
            foreach (KeyValuePair<string, bool> run in runs)
            {
                Font f = RunFont(run.Value);
                TextRenderer.DrawText(e.Graphics, run.Key, f, new Point(x, y), ForeColor, Flags);
                x += MeasureRunWidth(run.Key, f);
                if (run.Value) f.Dispose();
            }
        }
    }

    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    public class KeyCaptureDialog : Form
    {
        public string CapturedKey = "";
        public bool ClearRequested = false;
        private Label lbl;

        public KeyCaptureDialog(string actionLabel)
        {
            Text = Loc.T("Assegna tasto");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(500, 150);
            BackColor = Color.FromArgb(28, 24, 20);
            KeyPreview = true;

            lbl = new Label();
            lbl.Text = Loc.T("Premi il tasto da assegnare a: ") + actionLabel + Loc.T("\r\n\r\nEsc per annullare. Canc per rimuovere il tasto.");
            lbl.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(250, 240, 220);
            lbl.Location = new Point(20, 22);
            lbl.Size = new Size(460, 70);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(lbl);

            Label hint = new Label();
            hint.Text = Loc.T("In attesa del tasto...");
            hint.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            hint.ForeColor = Color.FromArgb(255, 200, 110);
            hint.Location = new Point(20, 100);
            hint.Size = new Size(460, 24);
            hint.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(hint);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            if (e.KeyCode == Keys.Delete)
            {
                ClearRequested = true;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            string k = KeyNames.FromKeyEventArgs(e);
            if (k.Length > 0)
            {
                CapturedKey = k;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }

    public class RoundedProgressBar : Control
    {
        private int _value = 0;
        private int _minimum = 0;
        private int _maximum = 100;

        public int Value
        {
            get { return _value; }
            set { _value = value; Invalidate(); }
        }
        public int Minimum { get { return _minimum; } set { _minimum = value; Invalidate(); } }
        public int Maximum { get { return _maximum; } set { _maximum = value; Invalidate(); } }

        public RoundedProgressBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            ForeColor = Color.White;
            Size = new Size(200, 24);
            UpdateRegion();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            try
            {
                if (Width <= 0 || Height <= 0) return;
                using (GraphicsPath path = RoundRect(new Rectangle(0, 0, Width, Height), Height / 2))
                    Region = new Region(path);
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Height / 2;
            using (GraphicsPath path = RoundRect(r, radius))
            {
                using (SolidBrush bg = new SolidBrush(BackColor))
                    g.FillPath(bg, path);
            }
            int range = Math.Max(1, Maximum - Minimum);
            int pct = (int)Math.Round(100.0 * (_value - Minimum) / range);
            if (pct < 0) pct = 0;
            if (pct > 100) pct = 100;
            int fillWidth = (int)Math.Round((Width - 2) * pct / 100.0);
            if (fillWidth > 0)
            {
                int fillRadius = Math.Min(radius, Math.Max(2, fillWidth / 2));
                Rectangle fillRect = new Rectangle(1, 1, Math.Max(1, fillWidth), Height - 2);
                using (GraphicsPath clipPath = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), radius))
                {
                    g.SetClip(clipPath);
                    using (GraphicsPath fillPath = RoundRect(fillRect, fillRadius))
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(0x3d, 0xcb, 0x0b)))
                        g.FillPath(fill, fillPath);
                    g.ResetClip();
                }
            }
            string text = pct + "%";
            using (Font f = new Font("Segoe UI", 9f, FontStyle.Bold))
            {
                Size sz = TextRenderer.MeasureText(text, f);
                int x = Width - sz.Width - 10;
                int y = (Height - sz.Height) / 2;
                TextRenderer.DrawText(g, text, f, new Point(x, y), ForeColor,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    public class LauncherForm : Form
    {
        private Font F(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        private static readonly Color TextLight = Color.FromArgb(255, 255, 255);
        private static readonly Color TextMuted = Color.FromArgb(160, 160, 160);
        private static readonly Color Gold = Color.FromArgb(255, 255, 255);
        private static readonly Color Green = Color.FromArgb(0x3d, 0xcb, 0x0b);
        private static readonly Color Red = Color.FromArgb(255, 45, 45);
        private static readonly Color FieldBg = Color.FromArgb(38, 30, 22);
        private static readonly Color BtnBg = Color.FromArgb(150, 100, 52);
        private static readonly Color BtnBorder = Color.FromArgb(70, 42, 16);

        private LauncherConfig cfg;
        private bool loading = true;
        private bool building = false;
        private bool toolAutoInstallFailed = false;
        private RoundedProgressBar pbBuild;

        private WoodButton[] menuButtons;
        private Panel contentHost;
        private Panel[] panels;

        // Gioco
        private TextBox tbGame, tbSaves, tbLog;
        private Label lblGameCheck, lblSavesCheck, lblBuildStatus;
        private GlassButton btnBrowseGame, btnBrowseGameFolder, btnBrowseSaves, btnOpenSaves, btnBuild, btnShortcut, btnPlay;
        private GlassButton btnOverlayKey;
        private GlassButton btnPadCombo;

        // Prestazioni
        private ComboBox cmbWindowMode, cmbResolution, cmbResScale, cmbAniso, cmbFxaa, cmbGpuDriver;
        private ToggleSwitch chkLetterbox, chkVsync, chkFps, chkMsaa, chkAsync, chkStore, chkShowStats, chkHideCursor;
        private ComboBox cmbFpsLimit;
        private Label lblFpsLabel;

        // Input
        private ToggleSwitch chkMnk, chkVibration;
        private ComboBox cmbDriver;
        private NumericUpDown nudLeftDz, nudRightDz;
        private Dictionary<string, TextBox> keyBoxes = new Dictionary<string, TextBox>();
        private GlassButton btnResetKeys;
        private Label lblVibTest;
        private Timer vibTimer;

        // Altro
        private ComboBox cmbLang;
        private ComboBox cmbLauncherLang;
        private GlassButton btnOpenSaves2, btnOpenLogs, btnOpenGame, btnResetAll;
        private Label lblInfo;

        private static readonly string[] ResOptions = { "1280x720", "1600x900", "1920x1080", "2560x1440", "3840x2160" };
        private static readonly int[] AnisoValues = { -1, 0, 2, 3, 4, 5 };
        private static readonly string[] AnisoLabels = { "Predefinito del gioco", "Spento", "2x", "4x", "8x", "16x" };
        private static readonly string[] FxaaValues = { "none", "fxaa", "fxaa_extreme" };
        private static readonly string[] FxaaLabels = { "Nessuno", "FXAA", "FXAA Extreme" };
        private static readonly string[] GpuDriverValues = { "d3d12", "vulkan" };
        private static readonly string[] GpuDriverLabels = { "Direct3D 12 (predefinito)", "Vulkan" };
        private static readonly string[] DriverValues = { "xinput,sdl3", "sdl3" };
        private static readonly string[] DriverLabels = { "XInput + SDL3 per controller Xbox (consigliato)", "SDL3 (solo SDL)" };

        private static readonly string[] FooterLines =
        {
            "Fairytale Fights (2009) \u2013 Xbox 360 Edition - Fan-made, unofficial PC recompilation project.",
            "Original game developed by Playlogic Entertainment. All original game content, trademarks and intellectual property belong to their respective owners.",
            "This project is not affiliated with, endorsed by, or sponsored by Playlogic Entertainment or any other rights holder. Credits: Playlogic Entertainment \u2013 Original game development"
        };

        public LauncherForm()
        {
            EnsureRexhid();
            cfg = LauncherConfig.Load();
            Loc.Lang = Math.Max(0, Math.Min(4, cfg.LauncherLanguage));
            Skin.Load();
            Text = "FairyTale Fight Recomp Launcher";
            ClientSize = new Size(1135, 800);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            DoubleBuffered = true;
            Font = F(9.5f);
            Cursor = Skin.MouseCursor != null ? Skin.MouseCursor : Cursors.Default;
            Icon = Skin.AppIcon;
            try { if (Icon == null) Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            if (Skin.Bg != null)
            {
                BackgroundImage = Skin.Bg;
                BackgroundImageLayout = ImageLayout.None;
            }

            using (GraphicsPath rp = RoundRect(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 24))
                Region = new Region(rp);

            BuildMenu();
            BuildContent();
            BuildHeader();
            BuildCloseButton();

            try { if (!Directory.Exists(LauncherPaths.UserDir)) Directory.CreateDirectory(LauncherPaths.UserDir); } catch { }
            ApplyConfigToUi();
            loading = false;
            cfg.SaveAll();
            UpdateGameCheck();
            UpdateBuildStatus();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Skin.Bg != null)
            {
                base.OnPaintBackground(e);
                return;
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(26, 24, 22)))
                e.Graphics.FillRectangle(b, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Titolo sezione (sopra il pannello principale)
            string[] titles = { Loc.T("GIOCO E PERCORSI").Replace("&", "&&"), Loc.T("PRESTAZIONI"), Loc.T("INPUT/CONTROLLI"), Loc.T("ALTRO...") };
            int idx = 0;
            try { idx = CurrentSection(); } catch { }
            using (Font f = Skin.Font(28f, FontStyle.Bold))
                TextRenderer.DrawText(g, titles[idx], f, new Rectangle(118, 130, 900, 44), TextLight,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            // Versione in basso a sinistra
            using (Font fv = Skin.Font(8.5f, FontStyle.Bold))
                TextRenderer.DrawText(g, "v" + LauncherPaths.AppVersion, fv, new Rectangle(42, 755, 300, 18), Color.FromArgb(200, 200, 200),
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding);

            // Alone chiaro attorno alla finestra (visibilita su sfondi scuri)
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < 4; i++)
            {
                int w = 2 + i * 5;
                int a = 70 - i * 15;
                if (a < 8) a = 8;
                int inset = 1 + i * 3;
                int r = 24 - i;
                if (r < 16) r = 16;
                using (Pen glow = new Pen(Color.FromArgb(a, 255, 255, 255), w))
                    g.DrawPath(glow, RoundRect(new Rectangle(inset, inset, ClientSize.Width - inset * 2, ClientSize.Height - inset * 2), r));
            }
            using (Pen border = new Pen(Color.FromArgb(160, 255, 255, 255), 1.5f))
                g.DrawPath(border, RoundRect(new Rectangle(1, 1, ClientSize.Width - 2, ClientSize.Height - 2), 24));
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // ------------------------------------------------------------------
        // Menu sinistro
        // ------------------------------------------------------------------
        private void BuildMenu()
        {
            menuButtons = new WoodButton[4];
            for (int i = 0; i < 4; i++)
            {
                WoodButton b = new WoodButton();
                b.NormalImage = (Skin.Sidebar != null && i < Skin.Sidebar.Length) ? Skin.Sidebar[i] : null;
                b.PressedImage = (Skin.SidebarPressed != null && i < Skin.SidebarPressed.Length) ? Skin.SidebarPressed[i] : null;
                b.Location = new Point(35, 204 + i * 68);
                b.Size = new Size(56, 56);
                b.Tag = i;
                b.Click += new EventHandler(OnMenuClick);
                Controls.Add(b);
                menuButtons[i] = b;
            }
            menuButtons[0].Selected = true;
        }

        private int CurrentSection()
        {
            if (menuButtons == null) return 0;
            for (int i = 0; i < menuButtons.Length; i++) if (menuButtons[i].Selected) return i;
            return 0;
        }

        private void OnMenuClick(object sender, EventArgs e)
        {
            int idx = (int)((Control)sender).Tag;
            ShowSection(idx);
        }

        private void BuildHeader()
        {
            // Testi sulle due "pillole" presenti in bg.png
                        Label l1 = new Label();
            l1.Text = "FAIRYTALE FIGHTS RECOMP.";
            l1.Location = new Point(112, 60);
            l1.Size = new Size(224, 30);
            l1.Font = Skin.Font(11f, FontStyle.Bold);
            l1.ForeColor = Color.White;
            l1.BackColor = Color.Transparent;
            l1.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(l1);

            Label l2 = new Label();
            l2.Text = "GITHUB REPO";
            l2.Location = new Point(356, 60);
            l2.Size = new Size(130, 30);
            l2.Font = Skin.Font(11f, FontStyle.Bold);
            l2.ForeColor = Color.White;
            l2.BackColor = Color.Transparent;
            l2.TextAlign = ContentAlignment.MiddleCenter;
            l2.Cursor = Cursors.Hand;
            l2.Click += delegate { try { Process.Start("https://github.com/DraftmanCorp/Fairytale-Fights-Recomp./releases"); } catch { } };
            Controls.Add(l2);
        }

        private void BuildCloseButton()
        {
            PictureBox pb = new PictureBox();
            pb.Image = Skin.CloseBtn;
            pb.Location = new Point(1056, 33);
            pb.Size = new Size(48, 47);
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.BackColor = Color.Transparent;
            pb.Cursor = Skin.MouseCursor != null ? Skin.MouseCursor : Cursors.Default;
            pb.MouseEnter += delegate { if (Skin.CloseBtnHover != null) pb.Image = Skin.CloseBtnHover; };
            pb.MouseLeave += delegate { if (Skin.CloseBtn != null) pb.Image = Skin.CloseBtn; };
            pb.Click += delegate { Close(); };
            Controls.Add(pb);
        }

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        private void ShowSection(int idx)
        {
            for (int i = 0; i < menuButtons.Length; i++)
            {
                menuButtons[i].Selected = (i == idx);
                panels[i].Visible = (i == idx);
            }
            Invalidate();
        }

        // ------------------------------------------------------------------
        // Helper di costruzione controlli
        // ------------------------------------------------------------------
        private Label AddLabel(Control parent, string text, int x, int y, int w, int h, float size, bool bold, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.Font = F(size, bold ? FontStyle.Bold : FontStyle.Regular);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            parent.Controls.Add(l);
            return l;
        }

        private ToggleSwitch AddCheck(Control parent, string text, int x, int y, int w, EventHandler onChanged)
        {
            Panel layer = new Panel();
            layer.Location = new Point(x, y);
            layer.Size = new Size(w, 33);
            layer.BackColor = Color.FromArgb(0x14, 0x14, 0x14);
            layer.Region = new Region(RoundRect(new Rectangle(0, 0, w, 33), 16));
            parent.Controls.Add(layer);

            Label l = new Label();
            l.Text = text;
            l.Location = new Point(10, 7);
            l.Size = new Size(Math.Max(40, w - 72), 20);
            l.Font = F(10f);
            l.ForeColor = TextLight;
            l.BackColor = Color.Transparent;
            layer.Controls.Add(l);

            ToggleSwitch c = new ToggleSwitch();
            c.Location = new Point(w - 57, 0);
            c.Size = new Size(57, 33);
            if (onChanged != null) c.CheckedChanged += onChanged;
            layer.Controls.Add(c);
            return c;
        }

        private ComboBox AddCombo(Control parent, int x, int y, int w, string[] items, EventHandler onChanged, int h = 28)
        {
            Panel container = new Panel();
            container.Location = new Point(x, y);
            container.Size = new Size(w, h);
            container.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            container.Region = new Region(RoundRect(new Rectangle(0, 0, w, h), 6));
            DarkComboBox c = new DarkComboBox();
            // Nessun bordo attorno al combo: solo sfondo e freccia.
            container.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            parent.Controls.Add(container);
            int innerH = h - 4;
            c.Location = new Point(7, 2);
            c.Size = new Size(w - 14, innerH);
            c.ItemHeight = Math.Min(24, innerH);
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Font = F(10f);
            c.Items.AddRange(items);
            c.DrawItem += delegate(object s, DrawItemEventArgs e)
            {
                if (e.Index < 0) return;
                using (SolidBrush b = new SolidBrush(Color.FromArgb(0x2a, 0x2a, 0x2a)))
                    e.Graphics.FillRectangle(b, e.Bounds);
                string txt = c.Items[e.Index].ToString();
                Rectangle tr = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, txt, c.Font, tr, TextLight,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    using (Pen pen = new Pen(Color.FromArgb(0x5a, 0x5a, 0x5a), 1f))
                        e.Graphics.DrawRectangle(pen, e.Bounds.X + 1, e.Bounds.Y + 1, e.Bounds.Width - 3, e.Bounds.Height - 3);
                }
            };
            c.SelectedIndexChanged += onChanged;
            container.Controls.Add(c);
            return c;
        }

        private GlassButton AddButton(Control parent, string text, int x, int y, int w, int h, EventHandler onClick)
        {
            return AddButton(parent, text, x, y, w, h, Color.FromArgb(0x5a, 0x5a, 0x5a), Color.FromArgb(0x2a, 0x2a, 0x2a), onClick);
        }

        private GlassButton AddButton(Control parent, string text, int x, int y, int w, int h, Color back, Color hover, EventHandler onClick)
        {
            GlassButton b = new GlassButton(back, hover, true);
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.Font = F(9.5f, FontStyle.Bold);
            if (onClick != null) b.Click += onClick;
            parent.Controls.Add(b);
            return b;
        }

        private TextBox AddTextBox(Control parent, int x, int y, int w, int h = 28)
        {
            Panel container = new Panel();
            container.Location = new Point(x, y);
            container.Size = new Size(w, h);
            container.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            container.Region = new Region(RoundRect(new Rectangle(0, 0, w, h), 6));
            // Nessun bordo: solo sfondo.
            parent.Controls.Add(container);

            TextBox t = new TextBox();
            t.AutoSize = false;
            t.Font = F(10f);
            int innerH = 20;
            t.Location = new Point(7, (h - innerH) / 2);
            t.Size = new Size(w - 14, innerH);
            t.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            t.ForeColor = TextLight;
            t.BorderStyle = BorderStyle.None;
            container.Controls.Add(t);
            return t;
        }

        private NumericUpDown AddNumeric(Control parent, int x, int y, int w, decimal min, decimal max, int decimals, int h = 28)
        {
            Panel container = new Panel();
            container.Location = new Point(x, y);
            container.Size = new Size(w, h);
            container.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            container.Region = new Region(RoundRect(new Rectangle(0, 0, w, h), 6));
            // Nessun bordo: solo sfondo.
            parent.Controls.Add(container);

            NumericUpDown n = new NumericUpDown();
            int innerH = 20;
            n.Location = new Point(7, (h - innerH) / 2);
            n.Size = new Size(w - 14, innerH);
            n.Minimum = min;
            n.Maximum = max;
            n.DecimalPlaces = decimals;
            n.Font = F(10f);
            n.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            n.ForeColor = TextLight;
            n.BorderStyle = BorderStyle.None;
            container.Controls.Add(n);
            return n;
        }

        // ------------------------------------------------------------------
        // Costruzione pannelli (dentro il rettangolo scuro di bg_section.jpg)
        // ------------------------------------------------------------------
        private void BuildContent()
        {
            contentHost = new Panel();
            contentHost.Location = new Point(109, 206);
            contentHost.Size = new Size(993, 560);
            contentHost.BackColor = Color.FromArgb(31, 31, 31);
            contentHost.Region = new Region(RoundRect(new Rectangle(0, 0, 993, 560), 16));
            contentHost.Paint += new PaintEventHandler(OnContentHostPaint);
            Controls.Add(contentHost);

            panels = new Panel[4];
            for (int i = 0; i < 4; i++)
            {
                Panel p = new Panel();
                p.Location = new Point(10, 10);
                p.Size = new Size(973, 540);
                p.BackColor = Color.Transparent;
                p.Visible = (i == 0);
                contentHost.Controls.Add(p);
                panels[i] = p;
            }
            BuildPanelGame(panels[0]);
            BuildPanelPerf(panels[1]);
            BuildPanelInput(panels[2]);
            BuildPanelOther(panels[3]);
        }

        private void AddSeparator(Control parent, string text, int y)
        {
            AddLabel(parent, text, 18, y, 720, 22, 11f, true, Gold);
        }

        private void OnContentHostPaint(object sender, PaintEventArgs e)
        {
            // Il titolo viene disegnato nella finestra principale.
        }

        private void BuildPanelGame(Control p)
        {
            RunLabel lblGame = new RunLabel();
            lblGame.Location = new Point(18, 18);
            lblGame.Font = F(9.5f);
            lblGame.ForeColor = TextLight;
            lblGame.AddRun(Loc.T("Cartella di gioco o file ISO (con il file "), false);
            lblGame.AddRun("\u201Cdefault.xex\u201D", true);
            lblGame.AddRun(Loc.T(" e la cartella "), false);
            lblGame.AddRun("\u201CFFGame\u201D", true);
            lblGame.AddRun(Loc.T("):"), false);
            p.Controls.Add(lblGame);
            lblGameCheck = AddLabel(p, "", 18 + lblGame.Width + 5, 18, 600, 20, 9.5f, true, Green);
            tbGame = AddTextBox(p, 18, 40, 737, 40);
            tbGame.Leave += new EventHandler(delegate { cfg.GameFolder = tbGame.Text.Trim(); cfg.SaveAll(); UpdateGameCheck(); UpdateButtons(); });
            tbGame.TextChanged += new EventHandler(delegate { UpdateGameCheck(); UpdateButtons(); });
            btnBrowseGame = AddButton(p, Loc.T("ISO..."), 763, 40, 92, 40, new EventHandler(OnBrowseGame));
            btnBrowseGameFolder = AddButton(p, Loc.T("Cartella..."), 861, 40, 110, 40, new EventHandler(OnBrowseGameFolder));

            RunLabel lblSaves = new RunLabel();
            lblSaves.Location = new Point(18, 86);
            lblSaves.Font = F(9.5f);
            lblSaves.ForeColor = TextLight;
            lblSaves.AddRun(Loc.T("Cartella dei salvataggi ("), false);
            lblSaves.AddRun("\u201Cuser\u201D", true);
            lblSaves.AddRun(Loc.T(" se non esiste verrà creata):"), false);
            p.Controls.Add(lblSaves);
            lblSavesCheck = AddLabel(p, "", 18 + lblSaves.Width + 5, 86, 580, 20, 9.5f, true, TextLight);
            tbSaves = AddTextBox(p, 18, 108, 757, 40);
            tbSaves.TextChanged += new EventHandler(delegate { UpdateSavesCheck(); });
            tbSaves.Leave += new EventHandler(delegate { cfg.SavesFolder = tbSaves.Text.Trim(); cfg.SaveAll(); UpdateSavesCheck(); });
            btnBrowseSaves = AddButton(p, Loc.T("Sfoglia..."), 785, 108, 92, 40, new EventHandler(OnBrowseSaves));
            btnOpenSaves = AddButton(p, Loc.T("Apri"), 885, 108, 70, 40, new EventHandler(OnOpenSaves));

            AddLabel(p, Loc.T("Lingua di gioco:"), 18, 154, 172, 20, 9.5f, false, TextLight);
            string[] gameLangLabels = new string[LauncherConfig.LanguageLabels.Length];
            for (int i = 0; i < gameLangLabels.Length; i++) gameLangLabels[i] = Loc.T(LauncherConfig.LanguageLabels[i]);
            cmbLang = AddCombo(p, 18, 176, 250, gameLangLabels, new EventHandler(OnLanguageChanged), 40);
            AddLabel(p, Loc.T("Il gioco e disponibile in 5 lingue (testi, menu e sottotitoli). La scelta si applica al prossimo avvio del gioco."), 18, 218, 937, 18, 8.5f, false, TextMuted);

            AddSeparator(p, Loc.T("Compilazione del gioco"), 242);

            lblBuildStatus = AddLabel(p, "", 18, 272, 937, 20, 10f, true, TextLight);

            btnBuild = AddButton(p, Loc.T("Verifica e compila"), 18, 300, 200, 40, new EventHandler(OnBuildClick));
            btnBuild.Font = F(10.5f, FontStyle.Bold);
            btnShortcut = AddButton(p, Loc.T("Crea collegamento sul desktop"), 228, 300, 270, 40, new EventHandler(OnShortcutClick));
            btnPlay = AddButton(p, Loc.T("Avvia gioco"), 508, 300, 160, 40, Color.FromArgb(0x3d, 0xcb, 0x0b), Color.FromArgb(0x2a, 0x2a, 0x2a), new EventHandler(OnPlayClick));
            btnPlay.ForeColor = Color.Black;

            pbBuild = new RoundedProgressBar();
            pbBuild.Location = new Point(18, 352);
            pbBuild.Size = new Size(937, 24);
            pbBuild.Minimum = 0;
            pbBuild.Maximum = 100;
            pbBuild.Value = 0;
            p.Controls.Add(pbBuild);

            Panel logContainer = new Panel();
            logContainer.Location = new Point(18, 388);
            logContainer.Size = new Size(937, 148);
            logContainer.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            logContainer.Region = new Region(RoundRect(new Rectangle(0, 0, 937, 148), 6));
            logContainer.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Color.FromArgb(0x89, 0x89, 0x89), 1f))
                    e.Graphics.DrawPath(pen, RoundRect(new Rectangle(2, 2, 933, 144), 6));
            };
            p.Controls.Add(logContainer);

            tbLog = new TextBox();
            tbLog.Location = new Point(4, 4);
            tbLog.Size = new Size(929, 140);
            tbLog.Multiline = true;
            tbLog.ReadOnly = true;
            tbLog.ScrollBars = ScrollBars.Vertical;
            tbLog.Font = new Font("Consolas", 8.5f);
            tbLog.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            tbLog.ForeColor = Color.FromArgb(220, 220, 210);
            tbLog.BorderStyle = BorderStyle.None;
            tbLog.WordWrap = false;
            logContainer.Controls.Add(tbLog);
        }

        private void BuildPanelPerf(Control p)
        {
            // Colonna sinistra: dropdown
            int lx = 18;
            int ly = 18;
            int lstep = 62;

            AddLabel(p, Loc.T("Schermo:"), lx, ly, 260, 18, 9.5f, false, TextLight);
            cmbWindowMode = AddCombo(p, lx, ly + 20, 300, new string[] { Loc.T("Schermo intero (senza bordi)"), Loc.T("Schermo intero esclusivo"), Loc.T("Finestra") }, new EventHandler(OnPerfChanged), 40);
            ly += lstep;

            AddLabel(p, Loc.T("Risoluzione video:"), lx, ly, 260, 18, 9.5f, false, TextLight);
            cmbResolution = AddCombo(p, lx, ly + 20, 300, ResOptions, new EventHandler(OnPerfChanged), 40);
            ly += lstep;

            AddLabel(p, Loc.T("Scala di Rendering:"), lx, ly, 260, 18, 9.5f, false, TextLight);
            cmbResScale = AddCombo(p, lx, ly + 20, 300, new string[]
            {
                Loc.T("1x - nativo 1280x720"),
                "2x - 2560x1440",
                "3x - 3840x2160",
                "4x - 5120x2880"
            }, new EventHandler(OnPerfChanged), 40);
            ly += lstep;

            AddLabel(p, Loc.T("Antialiasing:"), lx, ly, 260, 18, 9.5f, false, TextLight);
            string[] fxaaTr = new string[FxaaLabels.Length];
            for (int i = 0; i < fxaaTr.Length; i++) fxaaTr[i] = Loc.T(FxaaLabels[i]);
            cmbFxaa = AddCombo(p, lx, ly + 20, 300, fxaaTr, new EventHandler(OnPerfChanged), 40);
            ly += lstep;

            AddLabel(p, Loc.T("Filtro anisotropico:"), lx, ly, 260, 18, 9.5f, false, TextLight);
            string[] anisoTr = new string[AnisoLabels.Length];
            for (int i = 0; i < anisoTr.Length; i++) anisoTr[i] = Loc.T(AnisoLabels[i]);
            cmbAniso = AddCombo(p, lx, ly + 20, 300, anisoTr, new EventHandler(OnPerfChanged), 40);
            ly += lstep;

            AddLabel(p, Loc.T("Driver grafico:"), lx, ly, 260, 18, 9.5f, false, TextLight);
            string[] drvTr = new string[GpuDriverLabels.Length];
            for (int i = 0; i < drvTr.Length; i++) drvTr[i] = Loc.T(GpuDriverLabels[i]);
            cmbGpuDriver = AddCombo(p, lx, ly + 20, 300, drvTr, new EventHandler(OnPerfChanged), 40);
            ly += lstep;

            AddLabel(p,
                Loc.T("Apri l'overlay in gioco con F4 o dal controller."),
                lx, ly + 4, 320, 18, 8.5f, false, TextMuted);

            // Colonna destra: toggle su layer #141414
            int rx = 360;
            int ry = 18;
            int rstep = 40;
            int rw = 595;

            chkLetterbox = AddCheck(p, Loc.T("Mantieni proporzioni 16:9 (bande nere)"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep;
            chkVsync = AddCheck(p, Loc.T("Sincronizzazione verticale (VSync)"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep;
            chkFps = AddCheck(p, Loc.T("Limita i FPS a:"), rx, ry, rw, new EventHandler(OnPerfChanged));
            lblFpsLabel = chkFps.Parent != null ? chkFps.Parent.Controls[0] as Label : null;
            string[] fpsLimitLabels = new string[] { "30 FPS", "60 FPS" };
            cmbFpsLimit = AddCombo(p, rx + 418, ry + 4, 100, fpsLimitLabels, new EventHandler(OnPerfChanged), 24);
            if (cmbFpsLimit.Parent != null) cmbFpsLimit.Parent.BringToFront();
            if (cmbFpsLimit is DarkComboBox) ((DarkComboBox)cmbFpsLimit).TextYOffset = -2;
            ry += rstep;
            chkMsaa = AddCheck(p, Loc.T("MSAA 2x nativo"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep;
            chkAsync = AddCheck(p, Loc.T("Compilazione shader asincrona (meno scatti)"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep;
            chkStore = AddCheck(p, Loc.T("Cache shader su disco (avvio piu veloce)"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep;
            chkHideCursor = AddCheck(p, Loc.T("Nascondi il cursore del mouse"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep;
            chkShowStats = AddCheck(p, Loc.T("Mostra FPS e driver in gioco"), rx, ry, rw, new EventHandler(OnPerfChanged));
            ry += rstep + 6;

            AddLabel(p, Loc.T("Tasto overlay in gioco:"), rx, ry + 10, 150, 18, 9.5f, false, TextLight);
            btnOverlayKey = AddButton(p, "F4", rx + 150, ry, 84, 33, new EventHandler(OnOverlayKeyClick));
            AddLabel(p, Loc.T("(VSync, FPS, filtri, letterbox...)"), rx + 246, ry + 12, 300, 18, 8.3f, false, TextMuted);
            ry += 40;
            AddLabel(p, Loc.T("Combinazione controller:"), rx, ry + 10, 170, 18, 9.5f, false, TextLight);
            btnPadCombo = AddButton(p, PadComboPretty(cfg.PadCombo), rx + 170, ry, 120, 33, new EventHandler(OnPadComboClick));
            AddLabel(p, Loc.T("(L3+R3 apre l'overlay)"), rx + 326, ry + 12, 260, 18, 8.3f, false, TextMuted);
            ry += 40;
            AddLabel(p,
                Loc.T("Note: scala di rendering, antialiasing e MSAA si applicano all'avvio del gioco.\r\n" +
                "Con 2x o 3x disattiva 'MSAA 2x nativo' e 'FXAA Extreme' per piu fluidita.\r\n" +
                "Backtick apre la console, F3 i dati di debug."),
                lx, 480, 724, 50, 8.3f, false, TextMuted);
        }

        private void BuildPanelInput(Control p)
        {
            AddLabel(p, Loc.T("Driver Controller:"), 18, 18, 260, 18, 9.5f, false, TextLight);
            string[] driverTr = new string[DriverLabels.Length];
            for (int i = 0; i < driverTr.Length; i++) driverTr[i] = Loc.T(DriverLabels[i]);
            cmbDriver = AddCombo(p, 18, 38, 340, driverTr, new EventHandler(OnInputChanged), 40);

            chkVibration = AddCheck(p, Loc.T("Vibrazione controller (se controller XBOX richiede ultimo driver):"), 370, 42, 491, new EventHandler(OnInputChanged));
            GlassButton btnVibTest = new GlassButton(Color.FromArgb(0x5a, 0x5a, 0x5a), Color.FromArgb(0x2a, 0x2a, 0x2a), true);
            btnVibTest.Text = Loc.T("Prova");
            btnVibTest.Location = new Point(871, 42);
            btnVibTest.Size = new Size(84, 33);
            btnVibTest.Font = F(8.5f, FontStyle.Bold);
            btnVibTest.Click += new EventHandler(OnTestVibrationClick);
            p.Controls.Add(btnVibTest);
            lblVibTest = AddLabel(p, "", 370, 76, 400, 16, 8.6f, false, TextMuted);

            AddLabel(p, Loc.T("Zona morta stick sinistro %:"), 18, 94, 220, 18, 9.5f, false, TextLight);
            nudLeftDz = AddNumeric(p, 18, 114, 70, 0, 95, 0);
            nudLeftDz.ValueChanged += new EventHandler(OnInputChanged);
            AddLabel(p, Loc.T("Zona morta stick destro %:"), 320, 94, 260, 18, 9.5f, false, TextLight);
            nudRightDz = AddNumeric(p, 320, 114, 70, 0, 95, 0);
            nudRightDz.ValueChanged += new EventHandler(OnInputChanged);

            chkMnk = AddCheck(p, Loc.T("Usa la tastiera come gamepad"), 18, 152, 685, new EventHandler(OnInputChanged));

            AddLabel(p, Loc.T("Mappatura tasti della tastiera"), 18, 198, 400, 20, 11f, true, Gold);
            btnResetKeys = AddButton(p, Loc.T("Ripristina tasti predefiniti"), 713, 152, 242, 33, new EventHandler(OnResetKeysClick));

            Panel scrollBorder = new Panel();
            scrollBorder.Location = new Point(18, 226);
            scrollBorder.Size = new Size(937, 278);
            scrollBorder.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            scrollBorder.Region = new Region(RoundRect(new Rectangle(0, 0, 937, 278), 6));
            scrollBorder.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Color.FromArgb(0x89, 0x89, 0x89), 1f))
                    e.Graphics.DrawPath(pen, RoundRect(new Rectangle(2, 2, 933, 274), 6));
            };
            p.Controls.Add(scrollBorder);

            DoubleBufferedPanel scroll = new DoubleBufferedPanel();
            scroll.Location = new Point(3, 3);
            scroll.Size = new Size(931, 272);
            scroll.AutoScroll = true;
            scroll.BackColor = Color.FromArgb(0x14, 0x14, 0x14);
            scrollBorder.Controls.Add(scroll);

            int rowH = 30;
            for (int i = 0; i < LauncherConfig.KeybindDefs.Length; i++)
            {
                KeybindDef def = LauncherConfig.KeybindDefs[i];
                int top = i * rowH;
                Label l = new Label();
                l.Text = Loc.T(def.Label);
                l.Location = new Point(8, top + 5);
                l.Size = new Size(260, 20);
                l.Font = F(9.5f);
                l.ForeColor = TextLight;
                l.BackColor = Color.FromArgb(0x14, 0x14, 0x14);
                scroll.Controls.Add(l);

                TextBox tb = AddTextBox(scroll, 278, top + 3, 390);
                tb.ReadOnly = true;
                tb.Font = new Font("Consolas", 9.5f);
                tb.Tag = def.Id;
                keyBoxes[def.Id] = tb;

                GlassButton bc = new GlassButton(BtnBg, Color.FromArgb(190, 134, 74), true);
                bc.Text = Loc.T("Cambia");
                bc.Location = new Point(678, top + 2);
                bc.Size = new Size(110, 25);
                bc.Font = F(8.5f, FontStyle.Bold);
                bc.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
                bc.Tag = def;
                bc.Click += new EventHandler(OnChangeKeyClick);
                scroll.Controls.Add(bc);

                GlassButton bx = new GlassButton(Color.FromArgb(0x5a, 0x5a, 0x5a), Color.FromArgb(0x2a, 0x2a, 0x2a), true);
                bx.Text = Loc.T("Cancella");
                bx.Location = new Point(798, top + 2);
                bx.Size = new Size(110, 25);
                bx.Font = F(8.5f, FontStyle.Bold);
                bx.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
                bx.Tag = def;
                bx.Click += new EventHandler(OnClearKeyClick);
                scroll.Controls.Add(bx);

            }

            AddLabel(p, Loc.T("Suggerimento: premi 'Cambia' e poi il tasto desiderato. Esc annulla, Canc rimuove il tasto."), 18, 510, 937, 16, 8.4f, false, TextMuted);
        }

        private void BuildPanelOther(Control p)
        {
            AddLabel(p, Loc.T("Cartelle:"), 18, 18, 172, 20, 9.5f, false, TextLight);
            btnOpenGame = AddButton(p, Loc.T("Apri cartella di gioco"), 18, 40, 190, 40, new EventHandler(OnOpenGame));
            btnOpenSaves2 = AddButton(p, Loc.T("Apri cartella di salvataggi"), 218, 40, 210, 40, new EventHandler(OnOpenSaves));
            btnOpenLogs = AddButton(p, Loc.T("Apri Log di gioco"), 438, 40, 170, 40, new EventHandler(OnOpenLogs));

            AddLabel(p, Loc.T("Lingua del launcher:"), 18, 90, 220, 20, 9.5f, false, TextLight);
            cmbLauncherLang = AddCombo(p, 18, 112, 300, Loc.Labels, new EventHandler(OnLauncherLanguageChanged), 40);

            AddLabel(p, Loc.T("Versione del Launcher:"), 18, 162, 220, 20, 9.5f, false, TextLight);
            Panel verContainer = new Panel();
            verContainer.Location = new Point(18, 184);
            verContainer.Size = new Size(300, 40);
            verContainer.BackColor = Color.FromArgb(0x2a, 0x2a, 0x2a);
            verContainer.Region = new Region(RoundRect(new Rectangle(0, 0, 300, 40), 6));
            // Nessun bordo: solo sfondo.
            p.Controls.Add(verContainer);
            Label verLbl = new Label();
            verLbl.Text = "FairyTale Fight Recomp v" + LauncherPaths.AppVersion;
            verLbl.Location = new Point(10, 10);
            verLbl.Size = new Size(280, 20);
            verLbl.Font = F(9.5f);
            verLbl.ForeColor = TextLight;
            verLbl.BackColor = Color.Transparent;
            verContainer.Controls.Add(verLbl);
            GlassButton btnUpdate = new GlassButton(Color.FromArgb(0x5a, 0x5a, 0x5a), Color.FromArgb(0x2a, 0x2a, 0x2a), true);
            btnUpdate.Text = Loc.T("Cerca aggiornamenti...");
            btnUpdate.Location = new Point(328, 184);
            btnUpdate.Size = new Size(170, 40);
            btnUpdate.Font = F(9.5f, FontStyle.Bold);
            btnUpdate.Click += new EventHandler(OnCheckUpdatesClick);
            if (Environment.GetEnvironmentVariable("RECOMPLAUNCHER") == "1")
            {
                btnUpdate.Enabled = false;
                btnUpdate.Text = "RecompLauncher keeps this up to date";
            }
            p.Controls.Add(btnUpdate);

            btnResetAll = AddButton(p, Loc.T("Ripristina impostazioni predefinite"), 18, 234, 290, 40, Color.FromArgb(0x5a, 0x5a, 0x5a), Color.FromArgb(0x2a, 0x2a, 0x2a), new EventHandler(OnResetAllClick));

            AddLabel(p, Loc.T("Informazioni e crediti:"), 18, 284, 260, 20, 11f, false, Gold);
            lblInfo = AddLabel(p, "", 18, 306, 724, 216, 9.5f, false, TextLight);
        }

        private void OnCheckUpdatesClick(object sender, EventArgs e)
        {
            string currentVersion = LauncherPaths.AppVersion;
            try
            {
                using (System.Net.WebClient wc = new System.Net.WebClient())
                {
                    wc.Headers.Add("User-Agent", "FairytaleFightsRecompLauncher");
                    string json = wc.DownloadString("https://api.github.com/repos/DraftmanCorp/Fairytale-Fights-Recomp/releases/latest");
                    System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
                    if (!m.Success)
                    {
                        MessageBox.Show(this, Loc.T("Impossibile leggere la versione remota."), Loc.T("Aggiornamenti"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string latest = m.Groups[1].Value.Trim().TrimStart('v', 'V');
                    if (IsNewerVersion(latest, currentVersion))
                    {
                        DialogResult r = MessageBox.Show(this,
                            Loc.T("Nuova versione disponibile: ") + latest + Loc.T(" (attuale: ") + currentVersion + Loc.T("). Aprire la pagina delle release?"),
                            Loc.T("Aggiornamenti"), MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (r == DialogResult.Yes)
                            try { Process.Start("https://github.com/DraftmanCorp/Fairytale-Fights-Recomp./releases"); } catch { }
                    }
                    else
                    {
                        MessageBox.Show(this, Loc.T("Sei già all'ultima versione (") + currentVersion + ").", Loc.T("Aggiornamenti"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch
            {
                try { Process.Start("https://github.com/DraftmanCorp/Fairytale-Fights-Recomp./releases"); } catch { }
            }
        }

        private static bool IsNewerVersion(string latest, string current)
        {
            string[] a = latest.Split('.');
            string[] b = current.Split('.');
            int n = Math.Max(a.Length, b.Length);
            for (int i = 0; i < n; i++)
            {
                int x = 0, y = 0;
                if (i < a.Length) int.TryParse(a[i], out x);
                if (i < b.Length) int.TryParse(b[i], out y);
                if (x > y) return true;
                if (x < y) return false;
            }
            return false;
        }

        // ------------------------------------------------------------------
        // Sincronizzazione configurazione <-> interfaccia
        // ------------------------------------------------------------------
        private void ApplyConfigToUi()
        {
            tbGame.Text = cfg.GameFolder;
            tbSaves.Text = cfg.SavesFolder;

            cmbWindowMode.SelectedIndex = Math.Max(0, Math.Min(2, cfg.WindowMode));
            int resIdx = Array.IndexOf(ResOptions, cfg.Resolution);
            if (resIdx < 0)
            {
                cmbResolution.Items.Add(cfg.Resolution);
                resIdx = cmbResolution.Items.Count - 1;
            }
            cmbResolution.SelectedIndex = resIdx;
            chkLetterbox.Checked = cfg.Letterbox;

            chkVsync.Checked = cfg.Vsync;
            chkFps.Checked = cfg.FpsLimitOn;
            int fpsIdx = (cfg.FpsLimit <= 30) ? 0 : 1;
            cmbFpsLimit.SelectedIndex = fpsIdx;
            chkFps.Enabled = !cfg.Vsync;
            cmbFpsLimit.Enabled = !cfg.Vsync && cfg.FpsLimitOn;
            if (lblFpsLabel != null) lblFpsLabel.ForeColor = cfg.Vsync ? TextMuted : TextLight;
            cmbResScale.SelectedIndex = Math.Max(0, Math.Min(3, cfg.ResScale - 1));
            int anisoIdx = Array.IndexOf(AnisoValues, cfg.Aniso);
            cmbAniso.SelectedIndex = anisoIdx >= 0 ? anisoIdx : 3;
            int fxIdx = Array.IndexOf(FxaaValues, cfg.Fxaa);
            cmbFxaa.SelectedIndex = fxIdx >= 0 ? fxIdx : 0;
            chkMsaa.Checked = cfg.NativeMsaa;
            chkAsync.Checked = cfg.AsyncShaders;
            int gpuDrvIdx = Array.IndexOf(GpuDriverValues, cfg.GpuDriver);
            cmbGpuDriver.SelectedIndex = gpuDrvIdx >= 0 ? gpuDrvIdx : 0;
            chkStore.Checked = cfg.StoreShaders;
            chkShowStats.Checked = cfg.ShowStats;
            chkHideCursor.Checked = cfg.HideCursor;
            btnOverlayKey.Text = KeyNames.Pretty(string.IsNullOrEmpty(cfg.OverlayKey) ? "F4" : cfg.OverlayKey);
            btnPadCombo.Text = PadComboPretty(cfg.PadCombo);

            chkMnk.Checked = cfg.MnkMode;
            chkVibration.Checked = cfg.Vibration;
            int drvIdx = Array.IndexOf(DriverValues, cfg.InputDrivers);
            cmbDriver.SelectedIndex = drvIdx >= 0 ? drvIdx : 0;
            nudLeftDz.Value = (decimal)Math.Max(0.0, Math.Min(95.0, cfg.LeftDeadzone * 100.0));
            nudRightDz.Value = (decimal)Math.Max(0.0, Math.Min(95.0, cfg.RightDeadzone * 100.0));

            int langIdx = Array.IndexOf(LauncherConfig.LanguageIds, cfg.Language);
            cmbLang.SelectedIndex = langIdx >= 0 ? langIdx : 0;
            cmbLauncherLang.SelectedIndex = Math.Max(0, Math.Min(4, cfg.LauncherLanguage));

            RefreshKeyRows();
            UpdateSavesCheck();
            UpdateInfoText();
        }

        private bool IsValidSavesFolder(string folder)
        {
            try
            {
                if (!Directory.Exists(folder)) return false;
                if (!Directory.Exists(Path.Combine(folder, "achievements"))) return false;
                if (!Directory.Exists(Path.Combine(folder, "cache"))) return false;
                foreach (string d in Directory.GetDirectories(folder))
                {
                    string name = Path.GetFileName(d);
                    if (name.Length == 8 && IsHex8(name)) return true;
                }
                return false;
            }
            catch { return false; }
        }

        private static bool IsHex8(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool ok = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!ok) return false;
            }
            return true;
        }

        private void UpdateSavesCheck()
        {
            if (tbSaves == null || lblSavesCheck == null) return;
            string folder = tbSaves.Text.Trim();
            if (string.IsNullOrEmpty(folder))
            {
                lblSavesCheck.Text = Loc.T("Se non c'è la creeremo noi nella radice del launcher.");
                lblSavesCheck.ForeColor = TextLight;
            }
            else if (IsValidSavesFolder(folder))
            {
                lblSavesCheck.Text = Loc.T("Dati trovati, percorso valido.");
                lblSavesCheck.ForeColor = Green;
            }
            else
            {
                lblSavesCheck.Text = Loc.T("Dati non trovati, creeremo nuovi dati in questo percorso.");
                lblSavesCheck.ForeColor = Red;
            }
        }

        private void RefreshKeyRows()
        {
            foreach (KeybindDef def in LauncherConfig.KeybindDefs)
            {
                TextBox tb;
                if (!keyBoxes.TryGetValue(def.Id, out tb)) continue;
                string v;
                if (!cfg.Keybinds.TryGetValue(def.Id, out v)) v = def.Default;
                tb.Text = KeyNames.Pretty(v);
            }
        }

        private void UpdateInfoText()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Loc.T("Fairytale Fights (2009) \u2013 Xbox 360 Recompilation Project"));
            sb.AppendLine(Loc.T("An unofficial, fan-made PC recompilation project."));
            sb.AppendLine(Loc.T("Original game developed by Playlogic Entertainment."));
            sb.AppendLine(Loc.T("All trademarks, copyrights and original game assets belong to their respective owners."));
            sb.AppendLine(Loc.T("This project is not affiliated with, endorsed by, or sponsored by the original developers or rights holders."));
            sb.AppendLine(Loc.T("Original game files are not included and must be obtained independently by the user."));
            sb.AppendLine();
            sb.AppendLine(Loc.T("Requisiti per compilare: Windows 10/11 a 64 bit, Visual Studio 2022 Build Tools (C++ e Windows SDK),"));
            sb.AppendLine(Loc.T("LLVM/Clang 22 o superiore, CMake 3.25 o superiore, Ninja. Il pulsante 'Verifica e compila' controlla questi strumenti"));
            sb.AppendLine(Loc.T("e mostra l'eventuale messaggio di errore nel registro."));
            lblInfo.Text = sb.ToString();
        }

        private void OnPerfChanged(object sender, EventArgs e)
        {
            if (loading) return;
            cfg.WindowMode = cmbWindowMode.SelectedIndex;
            cfg.Resolution = cmbResolution.SelectedItem != null ? cmbResolution.SelectedItem.ToString() : LauncherConfig.DefaultResolution;
            cfg.Letterbox = chkLetterbox.Checked;
            cfg.Vsync = chkVsync.Checked;
            cfg.FpsLimitOn = chkFps.Checked;
            int[] fpsVals = new int[] { 30, 60 };
            cfg.FpsLimit = cfg.FpsLimitOn ? fpsVals[Math.Max(0, cmbFpsLimit.SelectedIndex)] : 0.0;
            chkFps.Enabled = !cfg.Vsync;
            cmbFpsLimit.Enabled = !cfg.Vsync && cfg.FpsLimitOn;
            if (lblFpsLabel != null) lblFpsLabel.ForeColor = cfg.Vsync ? TextMuted : TextLight;
            cfg.ResScale = cmbResScale.SelectedIndex + 1;
            cfg.Aniso = AnisoValues[Math.Max(0, cmbAniso.SelectedIndex)];
            cfg.Fxaa = FxaaValues[Math.Max(0, cmbFxaa.SelectedIndex)];
            cfg.NativeMsaa = chkMsaa.Checked;
            cfg.AsyncShaders = chkAsync.Checked;
            cfg.StoreShaders = chkStore.Checked;
            cfg.GpuDriver = GpuDriverValues[Math.Max(0, cmbGpuDriver.SelectedIndex)];
            cfg.ShowStats = chkShowStats.Checked;
            cfg.HideCursor = chkHideCursor.Checked;
            if (cfg.CursorTimeout <= 0.0) cfg.CursorTimeout = 2.0;
            cfg.SaveAll();
        }

        private string PadComboPretty(string combo)
        {
            if (string.IsNullOrEmpty(combo)) return Loc.T("Disattivata");
            return combo.Replace("+", " + ");
        }

        private void OnPadComboClick(object sender, EventArgs e)
        {
            using (PadComboDialog dlg = new PadComboDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    cfg.PadCombo = dlg.DisableRequested ? "" : dlg.CapturedCombo;
                    btnPadCombo.Text = PadComboPretty(cfg.PadCombo);
                    cfg.SaveAll();
                }
            }
        }

        private void OnOverlayKeyClick(object sender, EventArgs e)
        {
            using (KeyCaptureDialog dlg = new KeyCaptureDialog(Loc.T("Menu prestazioni in gioco (overlay)")))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    if (dlg.ClearRequested) cfg.OverlayKey = "";
                    else if (dlg.CapturedKey.Length > 0) cfg.OverlayKey = dlg.CapturedKey;
                    if (string.IsNullOrEmpty(cfg.OverlayKey)) cfg.OverlayKey = "F4";
                    btnOverlayKey.Text = KeyNames.Pretty(cfg.OverlayKey);
                    cfg.SaveAll();
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public ushort wButtons;
            public byte bLeftTrigger;
            public byte bRightTrigger;
            public short sThumbLX;
            public short sThumbLY;
            public short sThumbRX;
            public short sThumbRY;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct XINPUT_VIBRATION
        {
            public ushort wLeftMotorSpeed;
            public ushort wRightMotorSpeed;
        }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
        private static extern uint XInputGetState14(uint index, out XINPUT_STATE state);

        [DllImport("xinput1_4.dll", EntryPoint = "XInputSetState")]
        private static extern uint XInputSetState14(uint index, ref XINPUT_VIBRATION vibration);

        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")]
        private static extern uint XInputGetState9(uint index, out XINPUT_STATE state);

        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputSetState")]
        private static extern uint XInputSetState9(uint index, ref XINPUT_VIBRATION vibration);

        private void SetRumble(int slot, ushort left, ushort right)
        {
            XINPUT_VIBRATION vib = new XINPUT_VIBRATION();
            vib.wLeftMotorSpeed = left;
            vib.wRightMotorSpeed = right;
            try { XInputSetState14((uint)slot, ref vib); }
            catch { try { XInputSetState9((uint)slot, ref vib); } catch { } }
        }

        private void OnTestVibrationClick(object sender, EventArgs e)
        {
            int slot = -1;
            for (uint i = 0; i < 4; i++)
            {
                try
                {
                    XINPUT_STATE s;
                    if (XInputGetState14(i, out s) == 0) { slot = (int)i; break; }
                }
                catch
                {
                    try
                    {
                        XINPUT_STATE s;
                        if (XInputGetState9(i, out s) == 0) { slot = (int)i; break; }
                    }
                    catch { break; }
                }
            }
            if (slot < 0)
            {
                lblVibTest.ForeColor = Red;
                lblVibTest.Text = Loc.T("Nessun controller XInput trovato.");
                return;
            }
            if (vibTimer != null) { vibTimer.Stop(); vibTimer.Dispose(); }
            SetRumble(slot, 45000, 45000);
            lblVibTest.ForeColor = Green;
            lblVibTest.Text = Loc.T("Vibrazione inviata al controller (slot ") + slot + ")...";
            vibTimer = new Timer();
            vibTimer.Interval = 500;
            vibTimer.Tick += new EventHandler(delegate
            {
                vibTimer.Stop();
                SetRumble(slot, 0, 0);
                lblVibTest.ForeColor = TextMuted;
                lblVibTest.Text = Loc.T("Prova vibrazione completata.");
            });
            vibTimer.Start();
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            if (loading) return;
            cfg.MnkMode = chkMnk.Checked;
            cfg.Vibration = chkVibration.Checked;
            cfg.InputDrivers = DriverValues[Math.Max(0, cmbDriver.SelectedIndex)];
            cfg.LeftDeadzone = Math.Round((double)nudLeftDz.Value / 100.0, 2);
            cfg.RightDeadzone = Math.Round((double)nudRightDz.Value / 100.0, 2);
            cfg.SaveAll();
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            if (loading) return;
            int idx = Math.Max(0, cmbLang.SelectedIndex);
            cfg.Language = LauncherConfig.LanguageIds[idx];
            cfg.SaveAll();
        }

        private void OnLauncherLanguageChanged(object sender, EventArgs e)
        {
            if (loading) return;
            int idx = Math.Max(0, Math.Min(4, cmbLauncherLang.SelectedIndex));
            cfg.LauncherLanguage = idx;
            Loc.Lang = idx;
            cfg.SaveAll();
            BeginInvoke(new MethodInvoker(RebuildContentForLanguage));
        }

        private void RebuildContentForLanguage()
        {
            int cur = CurrentSection();
            loading = true;
            try
            {
                if (contentHost != null)
                {
                    Controls.Remove(contentHost);
                    contentHost.Dispose();
                    contentHost = null;
                }
                keyBoxes.Clear();
                BuildContent();
                ApplyConfigToUi();
                ShowSection(cur);
            }
            finally { loading = false; }
            UpdateGameCheck();
            UpdateBuildStatus();
            Invalidate();
        }

        private void OnResetKeysClick(object sender, EventArgs e)
        {
            cfg.ResetKeybinds();
            RefreshKeyRows();
            cfg.SaveAll();
        }

        private void OnChangeKeyClick(object sender, EventArgs e)
        {
            KeybindDef def = (KeybindDef)((Control)sender).Tag;
            using (KeyCaptureDialog dlg = new KeyCaptureDialog(Loc.T(def.Label)))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    if (dlg.ClearRequested) cfg.Keybinds[def.Id] = "";
                    else if (dlg.CapturedKey.Length > 0) cfg.Keybinds[def.Id] = dlg.CapturedKey;
                    RefreshKeyRows();
                    cfg.SaveAll();
                }
            }
        }

        private void OnClearKeyClick(object sender, EventArgs e)
        {
            KeybindDef def = (KeybindDef)((Control)sender).Tag;
            cfg.Keybinds[def.Id] = "";
            RefreshKeyRows();
            cfg.SaveAll();
        }

        private void OnResetAllClick(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, Loc.T("Ripristinare tutte le impostazioni del launcher ai valori predefiniti?"), Loc.T("Conferma"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            LauncherConfig fresh = LauncherConfig.CreateDefault();
            fresh.GameFolder = cfg.GameFolder;
            fresh.SavesFolder = cfg.SavesFolder;
            cfg = fresh;
            Loc.Lang = Math.Max(0, Math.Min(4, cfg.LauncherLanguage));
            cfg.SaveAll();
            RebuildContentForLanguage();
        }

        // ------------------------------------------------------------------
        // Sezione Gioco
        // ------------------------------------------------------------------
        private bool IsValidGameSource(string folder)
        {
            if (string.IsNullOrEmpty(folder)) return false;
            try
            {
                if (File.Exists(folder)) return Xdvdfs.IsValidGameIso(folder);
                return Directory.Exists(folder)
                    && File.Exists(Path.Combine(folder, "default.xex"))
                    && Directory.Exists(Path.Combine(folder, "FFGame"));
            }
            catch { return false; }
        }

        private void UpdateGameCheck()
        {
            if (tbGame == null || lblGameCheck == null) return;
            string folder = tbGame.Text.Trim();
            bool ok = IsValidGameSource(folder);
            lblGameCheck.Text = ok
                ? Loc.T("File di gioco trovati.")
                : Loc.T("Cartella non valida.");
            lblGameCheck.ForeColor = ok ? Green : Red;
        }

        private void UpdateBuildStatus()
        {
            bool exe = File.Exists(LauncherPaths.GameExe);
            if (lblBuildStatus != null)
            {
                if (exe)
                {
                    DateTime t = File.GetLastWriteTime(LauncherPaths.GameExe);
                    lblBuildStatus.Text = Loc.T("Gioco compilato e pronto: ") + t.ToString("dd/MM/yyyy HH:mm") + " - " + LauncherPaths.GameExe;
                    lblBuildStatus.ForeColor = Green;
                }
                else
                {
                    lblBuildStatus.Text = Loc.T("Gioco non ancora compilato. Premi 'Verifica e compila' per generare 'FairyTale Fight Recomp.exe'.");
                    lblBuildStatus.ForeColor = Gold;
                }
            }
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            if (btnBuild == null) return;
            bool exe = File.Exists(LauncherPaths.GameExe);
            string folder = tbGame != null ? tbGame.Text.Trim() : cfg.GameFolder;
            bool valid = IsValidGameSource(folder);
            btnBuild.Enabled = !building && valid;
            btnShortcut.Enabled = !building && valid && exe;
            btnPlay.Enabled = !building && exe && valid;
            if (cmbLang != null) cmbLang.Enabled = !building && valid;
            btnBrowseGame.Enabled = !building;
            btnBrowseGameFolder.Enabled = !building;
            btnBrowseSaves.Enabled = !building;
        }

        private void ApplyGameSource(string chosen)
        {
            if (string.IsNullOrEmpty(chosen)) return;
            tbGame.Text = chosen;
            cfg.GameFolder = chosen;
            cfg.SaveAll();
            UpdateGameCheck();
            UpdateButtons();
        }

        private void OnBrowseGame(object sender, EventArgs e)
        {
            string current = tbGame.Text.Trim();
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = Loc.T("Scegli l'immagine disco di Fairytale Fights (.iso)");
                dlg.Filter = Loc.T("Immagine disco Fairytale Fights (*.iso)|*.iso|Tutti i file|*.*");
                try
                {
                    if (File.Exists(current))
                    {
                        dlg.InitialDirectory = Path.GetDirectoryName(current);
                        dlg.FileName = Path.GetFileName(current);
                    }
                    else if (Directory.Exists(current)) dlg.InitialDirectory = current;
                }
                catch { }
                if (dlg.ShowDialog(this) == DialogResult.OK) ApplyGameSource(dlg.FileName);
            }
        }

        private void OnBrowseGameFolder(object sender, EventArgs e)
        {
            string current = tbGame.Text.Trim();
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = Loc.T("Scegli la cartella con i file di gioco (default.xex e FFGame)");
                try
                {
                    if (Directory.Exists(current)) dlg.SelectedPath = current;
                    else if (File.Exists(current)) dlg.SelectedPath = Path.GetDirectoryName(current);
                }
                catch { }
                if (dlg.ShowDialog(this) == DialogResult.OK) ApplyGameSource(dlg.SelectedPath);
            }
        }

        private void OnBrowseSaves(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = Loc.T("Scegli la cartella dei salvataggi (viene creata se non esiste)");
                if (Directory.Exists(tbSaves.Text.Trim())) dlg.SelectedPath = tbSaves.Text.Trim();
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    tbSaves.Text = dlg.SelectedPath;
                    cfg.SavesFolder = dlg.SelectedPath;
                    cfg.SaveAll();
                    UpdateInfoText();
                }
            }
        }

        private void OnOpenSaves(object sender, EventArgs e)
        {
            string folder = cfg.EffectiveSavesFolder;
            try
            {
                if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder)) Directory.CreateDirectory(folder);
                if (!string.IsNullOrEmpty(folder)) Process.Start("explorer.exe", "\"" + folder + "\"");
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Loc.T("Errore"), MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void OnOpenGame(object sender, EventArgs e)
        {
            if (IsValidGameSource(cfg.GameFolder))
            {
                if (File.Exists(cfg.GameFolder)) Process.Start("explorer.exe", "/select,\"" + cfg.GameFolder + "\"");
                else Process.Start("explorer.exe", "\"" + cfg.GameFolder + "\"");
            }
            else MessageBox.Show(this, Loc.T("Seleziona prima una cartella di gioco valida."), Loc.T("Cartella gioco"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnOpenLogs(object sender, EventArgs e)
        {
            string logs = Path.Combine(LauncherPaths.ReleaseDir, "logs");
            try
            {
                if (Directory.Exists(logs)) Process.Start("explorer.exe", "\"" + logs + "\"");
                else MessageBox.Show(this, Loc.T("La cartella dei log non esiste ancora. Avvia il gioco almeno una volta."), Loc.T("Log"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Loc.T("Errore"), MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void AppendLog(string line)
        {
            if (tbLog.InvokeRequired)
            {
                tbLog.BeginInvoke(new MethodInvoker(delegate { AppendLog(line); }));
                return;
            }
            tbLog.AppendText(line + Environment.NewLine);
        }

        private void OnBuildClick(object sender, EventArgs e)
        {
            if (building) return;
            toolAutoInstallFailed = false;
            cfg.SaveAll();
            if (!IsValidGameSource(cfg.GameFolder))
            {
                MessageBox.Show(this, Loc.T("La cartella di gioco non e valida.\r\nServono i file default.xex e la cartella FFGame."), Loc.T("Verifica"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!File.Exists(LauncherPaths.BuildScript))
            {
                MessageBox.Show(this, Loc.T("Script di compilazione mancante:\r\n") + LauncherPaths.BuildScript, Loc.T("Verifica"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(Path.Combine(LauncherPaths.RecompDir, "CMakeLists.txt")))
            {
                MessageBox.Show(this, Loc.T("Progetto FairytaleFightsRecomp mancante in:\r\n") + LauncherPaths.RecompDir, Loc.T("Verifica"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ContinueBuildFlow(true);
        }

        private static string QueryVsWhere(string args)
        {
            try
            {
                string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                if (string.IsNullOrEmpty(pf86)) pf86 = "C:\\Program Files (x86)";
                string vswhere = Path.Combine(pf86, "Microsoft Visual Studio", "Installer", "vswhere.exe");
                if (!File.Exists(vswhere)) return null;
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = vswhere;
                psi.Arguments = args;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = false;
                using (Process p = Process.Start(psi))
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();
                    foreach (string line in output.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string s = line.Trim();
                        if (s.Length > 0 && Directory.Exists(s)) return s;
                    }
                }
            }
            catch { }
            return null;
        }

        private static string FindVs2022Root()
        {
            try
            {
                string q = QueryVsWhere("-products * -version [17.0,18.0) -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath");
                if (!string.IsNullOrEmpty(q)) return q;
                List<string> roots = new List<string>();
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86));
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles));
                foreach (string pf in roots)
                {
                    if (string.IsNullOrEmpty(pf)) continue;
                    string baseDir = Path.Combine(pf, "Microsoft Visual Studio", "2022");
                    if (!Directory.Exists(baseDir)) continue;
                    foreach (string edition in new string[] { "BuildTools", "Community", "Professional", "Enterprise" })
                    {
                        string cand = Path.Combine(baseDir, edition);
                        if (Directory.Exists(cand)) return cand;
                    }
                    foreach (string sub in Directory.GetDirectories(baseDir)) return sub;
                }
                string q2 = QueryVsWhere("-products * -version [17.0,18.0) -property installationPath");
                if (!string.IsNullOrEmpty(q2)) return q2;
            }
            catch { }
            return null;
        }

        private void LogToolStatus()
        {
            try
            {
                string vsRoot = FindVs2022Root();
                AppendLog("[STRUMENTI] Visual Studio 2022: " + (vsRoot ?? "non trovato"));
                AppendLog("[STRUMENTI] Compilatore C++ (MSVC): " + (HasMsvc(vsRoot) ? "OK" : "mancante"));
                AppendLog("[STRUMENTI] Windows SDK: " + (HasWindowsSdk() ? "OK" : "mancante"));
                AppendLog("[STRUMENTI] Clang: " + (HasClang() ? "OK" : "mancante"));
            }
            catch { }
        }

        private static bool HasMsvc(string vsRoot)
        {
            try
            {
                if (string.IsNullOrEmpty(vsRoot)) return false;
                string msvcRoot = Path.Combine(vsRoot, "VC", "Tools", "MSVC");
                if (!Directory.Exists(msvcRoot)) return false;
                foreach (string d in Directory.GetDirectories(msvcRoot))
                {
                    if (Directory.Exists(Path.Combine(d, "include")) && Directory.Exists(Path.Combine(d, "lib", "x64")))
                        return true;
                }
            }
            catch { }
            return false;
        }

        private static bool HasWindowsSdk()
        {
            try
            {
                string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                if (string.IsNullOrEmpty(pf86)) pf86 = "C:\\Program Files (x86)";
                string sdkRoot = null;
                try
                {
                    object v = Microsoft.Win32.Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows Kits\\Installed Roots", "KitsRoot10", null);
                    if (v is string && !string.IsNullOrEmpty((string)v)) sdkRoot = (string)v;
                }
                catch { }
                if (string.IsNullOrEmpty(sdkRoot)) sdkRoot = Path.Combine(pf86, "Windows Kits", "10");
                string incRoot = Path.Combine(sdkRoot, "Include");
                if (!Directory.Exists(incRoot)) return false;
                foreach (string d in Directory.GetDirectories(incRoot))
                {
                    string ver = Path.GetFileName(d);
                    if (File.Exists(Path.Combine(d, "um", "Windows.h")) && Directory.Exists(Path.Combine(sdkRoot, "Lib", ver, "um", "x64")))
                        return true;
                }
            }
            catch { }
            return false;
        }

        private static bool HasBuildTools()
        {
            string vsRoot = FindVs2022Root();
            return HasMsvc(vsRoot) && HasWindowsSdk();
        }

        private static bool HasClang()
        {
            try
            {
                List<string> dirs = new List<string>();
                string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                dirs.Add(Path.Combine(LauncherPaths.LauncherDir, "recomp-tools", "win-tools", "clang", "bin"));
                dirs.Add(Path.Combine(pf, "LLVM", "bin"));
                dirs.Add(Path.Combine(pf86, "LLVM", "bin"));
                dirs.Add(Path.Combine(local, "Programs", "LLVM", "bin"));
                foreach (string d in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
                    if (!string.IsNullOrEmpty(d)) dirs.Add(d);
                foreach (string d in dirs)
                {
                    try { if (File.Exists(Path.Combine(d, "clang.exe"))) return true; } catch { }
                }
            }
            catch { }
            return false;
        }

        private static string FindWinget()
        {
            try
            {
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string p = Path.Combine(local, "Microsoft", "WindowsApps", "winget.exe");
                if (File.Exists(p)) return p;
                foreach (string d in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
                {
                    if (string.IsNullOrEmpty(d)) continue;
                    string c = Path.Combine(d, "winget.exe");
                    if (File.Exists(c)) return c;
                }
            }
            catch { }
            return null;
        }

        private void ContinueBuildFlow(bool allowPrompt)
        {
            if (!HasBuildTools() || !HasClang()) LogToolStatus();
            if (!HasBuildTools())
            {
                if (toolAutoInstallFailed) allowPrompt = false;
                string vsRoot = FindVs2022Root();
                string askKey = vsRoot != null
                    ? "Visual Studio 2022 e installato ma mancano C++ o Windows SDK.\r\nVuoi aggiungerli ora? Serve il permesso di amministratore."
                    : "Per compilare servono Visual Studio 2022 Build Tools (C++ e Windows SDK, circa 6-8 GB).\r\nVuoi scaricarli e installarli ora con winget? Serve il permesso di amministratore.";
                if (allowPrompt && MessageBox.Show(this, Loc.T(askKey), Loc.T("Verifica"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    StartToolInstall("BuildTools");
                    return;
                }
                if (allowPrompt) return;
                AppendLog("[ERRORE] " + Loc.T("Installazione non riuscita o strumenti non rilevati. Riprova o installa manualmente."));
                AppendLog(Loc.T("Installazione manuale Build Tools: https://aka.ms/vs/17/release/vs_BuildTools.exe (carico 'Sviluppo di applicazioni desktop con C++')."));
                MessageBox.Show(this, Loc.T("Installazione non riuscita o strumenti non rilevati. Riprova o installa manualmente.") + "\r\n\r\n" + Loc.T("Installazione manuale Build Tools: https://aka.ms/vs/17/release/vs_BuildTools.exe (carico 'Sviluppo di applicazioni desktop con C++')."), Loc.T("Verifica"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!HasClang())
            {
                string clangDir = Path.Combine(LauncherPaths.LauncherDir, "recomp-tools", "win-tools", "clang", "bin");
                AppendLog("[ERRORE] " + Loc.T("Clang incluso nel pacchetto non trovato:") + " " + clangDir);
                MessageBox.Show(this, Loc.T("Clang incluso nel pacchetto non trovato:\r\n") + clangDir + "\r\n\r\n" + Loc.T("Reinstalla il pacchetto completo oppure copia la cartella recomp-tools\\win-tools\\clang."), Loc.T("Verifica"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartBuild();
        }

        // Il pacchetto SDK ridotto puo non contenere rexhid.dll: il launcher la ripristina.
        // Inoltre CMake controlla file Debug non usati dalla build Release: saltiamo quel controllo.
        private static void EnsureRexhid()
        {
            try
            {
                string dst = Path.Combine(LauncherPaths.LauncherDir, "recomp-tools", "rexglue-dist", "win-amd64", "bin", "rexhid.dll");
                if (!File.Exists(dst))
                {
                    using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("rexhid.dll"))
                    {
                        if (s != null)
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(dst));
                            using (FileStream fs = File.Create(dst)) s.CopyTo(fs);
                        }
                    }
                }
            }
            catch { }
            try
            {
                string sdk = Path.Combine(LauncherPaths.LauncherDir, "recomp-tools", "rexglue-dist");
                if (!Directory.Exists(sdk)) return;
                foreach (string f in Directory.GetFiles(sdk, "*Targets.cmake", SearchOption.AllDirectories))
                {
                    try
                    {
                        string txt = File.ReadAllText(f);
                        string patched = txt.Replace("if(NOT EXISTS \"${_cmake_file}\")", "if(FALSE)");
                        if (patched != txt) File.WriteAllText(f, patched, new UTF8Encoding(false));
                    }
                    catch { }
                }
            }
            catch { }
        }

        private int RunElevated(string file, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = file;
            psi.Arguments = args;
            psi.UseShellExecute = true;
            psi.Verb = "runas";
            psi.WorkingDirectory = LauncherPaths.LauncherDir;
            try
            {
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return 1;
                    p.WaitForExit();
                    return p.ExitCode;
                }
            }
            catch
            {
                return 1;
            }
        }

        private static void EnableTls()
        {
            try { System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072; }
            catch { }
        }

        private int InstallBuildTools()
        {
            EnableTls();
            string vsRoot = FindVs2022Root();
            string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string setup = Path.Combine(pf86, "Microsoft Visual Studio", "Installer", "setup.exe");
            if (vsRoot != null && File.Exists(setup))
            {
                AppendLog(Loc.T("Aggiunta del componente C++ e Windows SDK in corso..."));
                return RunElevated(setup, "modify --installPath \"" + vsRoot + "\" --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended --passive --norestart");
            }
            string winget = FindWinget();
            if (winget != null)
                return RunElevated(winget, "install Microsoft.VisualStudio.2022.BuildTools --override \"--wait --passive --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended\" --accept-source-agreements --accept-package-agreements");
            AppendLog(Loc.T("winget non trovato. Uso il download diretto."));
            AppendLog(Loc.T("Download di Visual Studio Build Tools in corso..."));
            string tmp = Path.Combine(Path.GetTempPath(), "vs_BuildTools.exe");
            using (System.Net.WebClient wc = new System.Net.WebClient())
                wc.DownloadFile("https://aka.ms/vs/17/release/vs_BuildTools.exe", tmp);
            return RunElevated(tmp, "--wait --passive --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended");
        }

        private int InstallClang()
        {
            EnableTls();
            string err = null;
            try
            {
                string url = null;
                using (System.Net.WebClient wc = new System.Net.WebClient())
                {
                    wc.Headers.Add("User-Agent", "FairyTaleRecompLauncher");
                    string json = wc.DownloadString("https://api.github.com/repos/llvm/llvm-project/releases?per_page=30");
                    System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]*/LLVM-[0-9.]+-win64\\.(?:exe|msi))\"");
                    if (m.Success) url = m.Groups[1].Value;
                }
                if (url != null)
                {
                    AppendLog(Loc.T("Download di LLVM/Clang in corso..."));
                    string tmp = Path.Combine(Path.GetTempPath(), "LLVM-setup" + Path.GetExtension(url));
                    using (System.Net.WebClient wc = new System.Net.WebClient())
                    {
                        wc.Headers.Add("User-Agent", "FairyTaleRecompLauncher");
                        wc.DownloadFile(url, tmp);
                    }
                    int c;
                    if (url.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
                        c = RunElevated("msiexec.exe", "/i \"" + tmp + "\" /qn /norestart");
                    else
                        c = RunElevated(tmp, "/S");
                    if (c == 0 || c == 3010) return c;
                    err = "codice " + c;
                }
            }
            catch (Exception ex) { err = ex.Message; }
            AppendLog(Loc.T("Download diretto non riuscito. Provo con winget.") + (err != null ? (" (" + err + ")") : ""));
            string winget = FindWinget();
            if (winget == null) throw new Exception((err != null ? err + " - " : "") + "winget non trovato");
            return RunElevated(winget, "install --id LLVM.LLVM -e --accept-source-agreements --accept-package-agreements");
        }

        private void StartToolInstall(string kind)
        {
            if (building) return;
            building = true;
            UpdateButtons();
            AppendLog(Loc.T(kind == "BuildTools" ? "Installazione di Visual Studio 2022 Build Tools in corso..." : "Installazione di LLVM/Clang in corso..."));
            System.Threading.Thread t = new System.Threading.Thread(delegate()
            {
                int code = 1;
                string err = null;
                try { code = kind == "BuildTools" ? InstallBuildTools() : InstallClang(); }
                catch (Exception ex) { err = ex.Message; }
                try
                {
                    if (IsHandleCreated)
                    {
                        BeginInvoke(new MethodInvoker(delegate
                        {
                            if (err != null) AppendLog("[ERRORE] " + err);
                            else if (code == 0 || code == 3010) AppendLog(Loc.T("Installazione completata. Controllo degli strumenti..."));
                            else AppendLog(Loc.T("Installazione non riuscita o strumenti non rilevati. Riprova o installa manualmente.") + " (" + code + ")");
                            toolAutoInstallFailed = (err != null || (code != 0 && code != 3010));
                            building = false;
                            UpdateButtons();
                            ContinueBuildFlow(false);
                        }));
                    }
                }
                catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void StartBuild()
        {
            building = true;
            tbLog.Clear();
            if (pbBuild != null) { try { pbBuild.Value = 0; pbBuild.Invalidate(); } catch { } }
            UpdateButtons();
            AppendLog(Loc.T("== Avvio verifica e compilazione (Release) =="));
            AppendLog("Script: " + LauncherPaths.BuildScript);

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + LauncherPaths.BuildScript + "\" -Preset win-amd64-release -GameRoot \"" + cfg.GameFolder + "\"";
                psi.WorkingDirectory = LauncherPaths.LauncherDir;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;

                Process proc = new Process();
                proc.StartInfo = psi;
                proc.OutputDataReceived += new DataReceivedEventHandler(delegate(object s, DataReceivedEventArgs a)
                {
                    if (a.Data != null)
                    {
                        UpdateBuildProgress(a.Data);
                        AppendLog(a.Data);
                    }
                });
                proc.ErrorDataReceived += new DataReceivedEventHandler(delegate(object s, DataReceivedEventArgs a)
                {
                    if (a.Data != null) AppendLog(a.Data);
                });
                proc.EnableRaisingEvents = true;
                proc.Exited += new EventHandler(delegate(object s, EventArgs a)
                {
                    int code = 1;
                    try { code = proc.ExitCode; } catch { }
                    try
                    {
                        if (IsHandleCreated) BeginInvoke(new MethodInvoker(delegate { OnBuildFinished(code); }));
                    }
                    catch { }
                });
                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
            }
            catch (Exception ex)
            {
                building = false;
                AppendLog(Loc.T("[ERRORE] Impossibile avviare la compilazione: ") + ex.Message);
                UpdateButtons();
            }
        }

        private void OnBuildFinished(int exitCode)
        {
            int code = exitCode;
            if (code == 0)
            {
                AppendLog(Loc.T("== Compilazione completata. Preparazione del file di gioco... =="));
                try
                {
                    if (!File.Exists(LauncherPaths.BuiltExe))
                        throw new Exception(Loc.T("File compilato non trovato: ") + LauncherPaths.BuiltExe);
                    File.Copy(LauncherPaths.BuiltExe, LauncherPaths.GameExe, true);
                    if (!File.Exists(Path.Combine(LauncherPaths.ReleaseDir, "SDL3.dll")))
                        AppendLog(Loc.T("[AVVISO] SDL3.dll non trovata nella cartella di uscita."));
                    AppendLog(Loc.T("Pronto: ") + LauncherPaths.GameExe);
                }
                catch (Exception ex)
                {
                    code = 1;
                    AppendLog(Loc.T("[ERRORE] ") + ex.Message);
                    AppendLog(Loc.T("Se il gioco e aperto, chiudilo e premi di nuovo 'Verifica e compila'."));
                }
            }
            building = false;
            if (code == 0) SetBuildProgress(100);
            UpdateBuildStatus();
            if (code == 0)
            {
                MessageBox.Show(this, Loc.T("Compilazione completata.\r\nIl file di gioco 'FairyTale Fight Recomp.exe' e pronto.\r\nOra puoi creare il collegamento sul desktop o avviare il gioco."), "FairyTale Fight Recomp", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, Loc.T("Compilazione non riuscita (codice ") + code + Loc.T(").\r\nLeggi il registro della compilazione per i dettagli."), "FairyTale Fight Recomp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateBuildProgress(string line)
        {
            try
            {
                System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(line ?? "", @"\[\s*(\d+)\s*/\s*(\d+)\s*\]");
                if (!m.Success) return;
                int cur = int.Parse(m.Groups[1].Value);
                int total = int.Parse(m.Groups[2].Value);
                if (total <= 0) return;
                int pct = (int)Math.Round(100.0 * cur / total);
                if (pct < 0) pct = 0;
                if (pct > 100) pct = 100;
                if (pbBuild != null && pbBuild.IsHandleCreated)
                {
                    if (pbBuild.InvokeRequired)
                        pbBuild.BeginInvoke(new MethodInvoker(delegate { SetBuildProgress(pct); }));
                    else
                        SetBuildProgress(pct);
                }
            }
            catch { }
        }

        private void SetBuildProgress(int pct)
        {
            try
            {
                if (pbBuild == null) return;
                if (pct < pbBuild.Minimum) pct = pbBuild.Minimum;
                if (pct > pbBuild.Maximum) pct = pbBuild.Maximum;
                pbBuild.Value = pct;
                pbBuild.Invalidate();
            }
            catch { }
        }

        private void OnShortcutClick(object sender, EventArgs e)
        {
            if (!File.Exists(LauncherPaths.GameExe))
            {
                MessageBox.Show(this, Loc.T("Prima compila il gioco con 'Verifica e compila'."), Loc.T("Collegamento"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string lnk = Path.Combine(desktop, "FairyTale Fight Recomp.lnk");
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(shellType);
                object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type scType = shortcut.GetType();
                scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { LauncherPaths.GameExe });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { LauncherPaths.ReleaseDir });
                scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "FairyTale Fight Recomp" });
                scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { LauncherPaths.LauncherExe + ",0" });
                scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);

                MessageBox.Show(this, Loc.T("Collegamento creato sul desktop:\r\n") + lnk, Loc.T("Collegamento"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.T("Creazione del collegamento non riuscita:\r\n") + ex.Message, Loc.T("Collegamento"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnPlayClick(object sender, EventArgs e)
        {
            cfg.SaveAll();
            if (!File.Exists(LauncherPaths.GameExe))
            {
                MessageBox.Show(this, Loc.T("Prima compila il gioco con 'Verifica e compila'."), Loc.T("Avvia gioco"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!IsValidGameSource(tbGame != null ? tbGame.Text.Trim() : cfg.GameFolder))
            {
                MessageBox.Show(this, Loc.T("La cartella di gioco non e valida.\r\nServono i file default.xex e la cartella FFGame."), Loc.T("Avvia gioco"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string savesDir = cfg.EffectiveSavesFolder;
                if (!string.IsNullOrEmpty(savesDir) && !Directory.Exists(savesDir))
                    Directory.CreateDirectory(savesDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.T("Impossibile creare la cartella salvataggi:\r\n") + ex.Message, Loc.T("Avvia gioco"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = LauncherPaths.GameExe;
                psi.WorkingDirectory = LauncherPaths.ReleaseDir;
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.T("Avvio non riuscito:\r\n") + ex.Message, Loc.T("Avvia gioco"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (building)
            {
                MessageBox.Show(this, Loc.T("Compilazione in corso: attendi che finisca prima di chiudere."), "FairyTale Fight Recomp", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
                return;
            }
            cfg.SaveAll();
            base.OnFormClosing(e);
        }
    }
}
