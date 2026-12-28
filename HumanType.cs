// HumanType - Kalradia Team - berk0-07 (MIT)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

static class Theme
{
    public static Color Bg = Color.FromArgb(22, 25, 32), Card = Color.FromArgb(33, 38, 48), Field = Color.FromArgb(44, 50, 63),
        Ink = Color.FromArgb(230, 233, 238), Dim = Color.FromArgb(146, 154, 170), Accent = Color.FromArgb(132, 182, 170);
    public static void Round(Graphics g, Color c, float x, float y, float w, float h, float r)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath p = new GraphicsPath())
        using (SolidBrush b = new SolidBrush(c))
        {
            float d = r * 2;
            p.AddArc(x, y, d, d, 180, 90); p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90); p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure(); g.FillPath(b, p);
        }
    }
}
class Card : Panel
{
    public Card() { BackColor = Theme.Card; DoubleBuffered = true; }
    protected override void OnPaint(PaintEventArgs e) { e.Graphics.Clear(Theme.Bg); Theme.Round(e.Graphics, Theme.Card, 0, 0, Width - 1, Height - 1, 14); }
}
class Pill : Control
{
    public bool Primary;
    bool over;
    public Pill() { DoubleBuffered = true; Cursor = Cursors.Hand; }
    protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent.BackColor);
        Color c = Primary ? Theme.Accent : Theme.Field;
        if (over) c = ControlPaint.Light(c, 0.2f);
        Theme.Round(e.Graphics, c, 0, 0, Width - 1, Height - 1, 10);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Primary ? Theme.Bg : Theme.Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
class Toggle : CheckBox
{
    public Toggle() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); Cursor = Cursors.Hand; }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent.BackColor);
        float h = Height - 6, w = h * 1.9f;
        Theme.Round(e.Graphics, Checked && Enabled ? Theme.Accent : Theme.Field, 0, 3, w, h, h / 2);
        Theme.Round(e.Graphics, Theme.Ink, Checked ? w - h + 3 : 3, 6, h - 6, h - 6, (h - 6) / 2);
        TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle((int)w + 10, 0, Width - (int)w - 10, Height),
            Enabled ? Theme.Ink : Theme.Dim, TextFormatFlags.VerticalCenter);
    }
}
class Slider : Control
{
    public int Min = 60, Max = 1200;
    int val = 300;
    public event EventHandler Changed;
    public int Value
    {
        get { return val; }
        set { val = Math.Max(Min, Math.Min(Max, value)); Invalidate(); if (Changed != null) Changed(this, EventArgs.Empty); }
    }
    public Slider() { DoubleBuffered = true; Cursor = Cursors.Hand; }
    void Pick(int x) { Value = Min + (Max - Min) * (x - Height / 2) / Math.Max(1, Width - Height); }
    protected override void OnMouseDown(MouseEventArgs e) { Pick(e.X); }
    protected override void OnMouseMove(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Pick(e.X); }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent.BackColor);
        float x = (float)(val - Min) / (Max - Min) * (Width - Height), y = Height / 2f - 3;
        Theme.Round(e.Graphics, Theme.Field, 0, y, Width - 1, 6, 3);
        Theme.Round(e.Graphics, Theme.Accent, 0, y, x + Height / 2f, 6, 3);
        Theme.Round(e.Graphics, Theme.Ink, x, 1, Height - 2, Height - 2, (Height - 2) / 2f);
    }
}

class HumanType : Form
{
    [StructLayout(LayoutKind.Sequential)] struct MOUSEINPUT { public int dx, dy; public uint data, flags, time; public IntPtr extra; }
    [StructLayout(LayoutKind.Sequential)] struct KEYBDINPUT { public ushort vk, scan; public uint flags, time; public IntPtr extra; }
    [StructLayout(LayoutKind.Explicit)] struct UNION { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)] struct INPUT { public uint type; public UNION u; }
    [DllImport("user32.dll")] static extern uint SendInput(uint n, INPUT[] i, int size);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int size);
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);

    TextBox text = new TextBox();
    Label[] keyLabels = new Label[3];
    Keys[] keys = { Keys.F8, Keys.F9, Keys.Escape };
    Slider speed = new Slider();
    Toggle human = new Toggle(), typos = new Toggle();
    Label status, speedLabel, count;
    Panel progress = new Panel();
    int capturing = -1;
    volatile bool typing, paused;
    ManualResetEvent stop = new ManualResetEvent(false);
    string settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HumanType.cfg");

    static float dpi = 1;

    static T Add<T>(Control parent, T c, int x, int y, int w, int h) where T : Control
    {
        c.SetBounds((int)(x * dpi), (int)(y * dpi), (int)(w * dpi), (int)(h * dpi)); parent.Controls.Add(c); return c;
    }
    Label Note(Control parent, string s, int x, int y, int w, int h, float size, Color color)
    {
        Label l = Add(parent, new Label(), x, y, w, h);
        l.Text = s; l.ForeColor = color; l.Font = new Font("Segoe UI", size);
        return l;
    }

    HumanType()
    {
        using (Graphics g = CreateGraphics()) dpi = g.DpiX / 96f;
        AutoScaleMode = AutoScaleMode.None;
        Text = "HumanType";
        ClientSize = new Size((int)(600 * dpi), (int)(574 * dpi));
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Theme.Bg; ForeColor = Theme.Ink;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        PictureBox logo = Add(this, new PictureBox(), 20, 14, 40, 40);
        logo.SizeMode = PictureBoxSizeMode.Zoom; logo.Image = new Icon(Icon, 48, 48).ToBitmap();
        Note(this, "HumanType", 70, 10, 250, 30, 15, Theme.Ink);
        Note(this, "Kalradia Team - berk0-07", 72, 40, 300, 20, 9, Theme.Dim);

        Card a = Add(this, new Card(), 16, 66, 568, 150);
        Note(a, "Metin", 16, 10, 200, 22, 10, Theme.Dim);
        count = Note(a, "0 karakter", 400, 10, 152, 22, 9, Theme.Dim);
        count.TextAlign = ContentAlignment.TopRight;
        text.Multiline = true; text.MaxLength = 0; text.ScrollBars = ScrollBars.Vertical;
        text.AcceptsReturn = true; text.AcceptsTab = true;
        text.BorderStyle = BorderStyle.None; text.BackColor = Theme.Field; text.ForeColor = Theme.Ink;
        Add(a, text, 16, 36, 536, 100);
        text.TextChanged += delegate { count.Text = text.TextLength + " karakter"; };

        Card b = Add(this, new Card(), 16, 226, 568, 118);
        string[] names = { "Başlat", "Duraklat / Devam", "Durdur" };
        for (int n = 0; n < 3; n++)
        {
            int id = n;
            Note(b, names[n], 16 + n * 182, 12, 170, 22, 9, Theme.Dim);
            keyLabels[n] = Note(b, "", 16 + n * 182, 34, 172, 34, 12, Theme.Ink);
            keyLabels[n].BackColor = Theme.Field; keyLabels[n].TextAlign = ContentAlignment.MiddleCenter;
            Pill assign = Add(b, new Pill(), 16 + n * 182, 74, 172, 32);
            assign.Text = "Tuş ata";
            assign.Click += delegate {
                if (typing) return;
                UnregisterHotKey(Handle, 1);
                ShowKeys();
                capturing = id; keyLabels[id].Text = "Tuşa bas...";
            };
        }

        Card c = Add(this, new Card(), 16, 354, 568, 122);
        speedLabel = Note(c, "", 16, 10, 400, 22, 10, Theme.Dim);
        Add(c, speed, 16, 38, 536, 20);
        speed.Changed += delegate { ShowSpeed(); };
        human.Text = "İnsanlaştırıcı"; human.Checked = true;
        Add(c, human, 16, 78, 200, 28);
        typos.Text = "Yanlış yazıp düzelt"; typos.Checked = true;
        Add(c, typos, 250, 78, 260, 28);
        human.CheckedChanged += delegate { typos.Enabled = human.Checked; typos.Invalidate(); };

        Pill go = Add(this, new Pill(), 16, 486, 568, 42);
        go.Primary = true; go.Text = "5 saniye sonra yazmaya başla";
        go.Font = new Font("Segoe UI Semibold", 11);
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;
        int left = 0;
        go.Click += delegate {
            if (typing || text.TextLength == 0) { status.Text = "Önce metni yapıştır."; return; }
            left = 5; status.Text = "Yazılacak yere tıkla: 5"; timer.Start();
        };
        timer.Tick += delegate {
            if (--left > 0) { status.Text = "Yazılacak yere tıkla: " + left; return; }
            timer.Stop();
            if (!typing) Start();
        };
        Panel track = Add(this, new Panel(), 16, 536, 568, 5);
        track.BackColor = Theme.Field;
        progress.BackColor = Theme.Accent;
        Add(track, progress, 0, 0, 0, 5);
        status = Note(this, "", 16, 546, 568, 22, 9, Theme.Dim);
        LoadSettings();
        ShowSpeed();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int on = 1;
        DwmSetWindowAttribute(Handle, 20, ref on, 4);
        SetWindowTheme(text.Handle, "DarkMode_Explorer", null);
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Register(); }

    void ShowSpeed() { speedLabel.Text = "Hız: dakikada yaklaşık " + speed.Value + " karakter"; }
    static string Name(Keys k) { return new KeysConverter().ConvertToString(k); }
    void ShowKeys() { capturing = -1; for (int n = 0; n < 3; n++) keyLabels[n].Text = Name(keys[n]); }

    bool Hot(int id, Keys k)
    {
        uint mod = 0x4000;
        if ((k & Keys.Alt) != 0) mod |= 1;
        if ((k & Keys.Control) != 0) mod |= 2;
        if ((k & Keys.Shift) != 0) mod |= 4;
        return RegisterHotKey(Handle, id, mod, (uint)(k & Keys.KeyCode));
    }
    void Register()
    {
        ShowKeys();
        status.Text = Hot(1, keys[0]) ? "Hazır. Yazılacak yere tıkla ve " + Name(keys[0]) + " tuşuna bas."
            : "Başlat tuşu kullanımda, başka bir tuş ata.";
    }

    protected override bool ProcessCmdKey(ref Message m, Keys data)
    {
        if (capturing < 0) return base.ProcessCmdKey(ref m, data);
        Keys k = data & Keys.KeyCode;
        if (k == Keys.ControlKey || k == Keys.ShiftKey || k == Keys.Menu) return true;
        int id = capturing;
        bool used = false;
        for (int n = 0; n < 3; n++) if (n != id && keys[n] == data) used = true;
        bool cancel = k == Keys.Escape && id != 2;
        if (!used && !cancel) keys[id] = data;
        Register();
        if (used && !cancel) status.Text = "Bu tuş zaten atanmış.";
        return true;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312)
        {
            int id = m.WParam.ToInt32();
            if (id == 1) { if (typing) stop.Set(); else Start(); }
            else if (id == 2) stop.Set();
            else if (id == 3 && typing)
            {
                paused = !paused;
                status.Text = paused ? "Duraklatıldı. Devam için " + Name(keys[1]) + "." : "Yazılıyor...";
            }
        }
        base.WndProc(ref m);
    }

    void Start()
    {
        string s = text.Text.Replace("\r\n", "\n");
        if (s.Length == 0) { status.Text = "Önce metni yapıştır."; return; }
        if (GetForegroundWindow() == Handle) { status.Text = "Önce yazılacak pencereye tıkla."; return; }
        typing = true; paused = false; stop.Reset();
        bool ok = Hot(2, keys[2]) & Hot(3, keys[1]);
        status.Text = ok ? "Yazılıyor... " + Name(keys[1]) + " duraklatır, " + Name(keys[2]) + " durdurur."
            : "Yazılıyor... (bir tuş kullanımda, " + Name(keys[0]) + " ile durdurabilirsin)";
        int cpm = speed.Value; bool h = human.Checked, t = human.Checked && typos.Checked;
        Thread th = new Thread(delegate() { Run(s, cpm, h, t); });
        th.IsBackground = true; th.Start();
    }

    void WaitRelease()
    {
        bool down = true;
        while (down && !stop.WaitOne(20))
        {
            down = (GetAsyncKeyState(0x10) & 0x8000) != 0 || (GetAsyncKeyState(0x11) & 0x8000) != 0 || (GetAsyncKeyState(0x12) & 0x8000) != 0;
            foreach (Keys k in keys) if ((GetAsyncKeyState((int)(k & Keys.KeyCode)) & 0x8000) != 0) down = true;
        }
    }

    void Run(string s, int cpm, bool h, bool t)
    {
        Random r = new Random();
        WaitRelease();
        IntPtr target = GetForegroundWindow();
        blocked = false;
        int baseMs = 60000 / cpm, i = 0;
        string result = "Bitti.";
        for (; i < s.Length; i++)
        {
            if (paused)
            {
                while (paused && !stop.WaitOne(50)) { }
                WaitRelease();
            }
            if (stop.WaitOne(0)) { result = "Durduruldu."; break; }
            if (blocked) { result = "Windows tuşları engelledi (hedef program yönetici olabilir)."; break; }
            if (GetForegroundWindow() != target) { result = "Pencere değişti, durduruldu."; break; }
            char c = s[i];
            if (t && char.IsLetter(c) && r.Next(100) < 3)
            {
                char wrong = Neighbor(c, r);
                if (wrong != c)
                {
                    Send(wrong);
                    bool cancelled = stop.WaitOne(baseMs + r.Next(150, 400));
                    Key(8);
                    if (cancelled) { result = "Durduruldu."; break; }
                    stop.WaitOne(baseMs);
                }
            }
            if (c == '\n') Key(13); else if (c == '\t') Key(9); else Send(c);
            int wait = baseMs;
            if (h)
            {
                wait = (int)(baseMs * (0.4 + r.NextDouble() * 1.1));
                if (c == ' ' && r.Next(100) < 10) wait += r.Next(150, 500);
                if (".!?".IndexOf(c) >= 0) wait += r.Next(250, 800);
                if (",;:".IndexOf(c) >= 0) wait += r.Next(100, 300);
                if (c == '\n') wait += r.Next(400, 1100);
            }
            int done = i + 1;
            Ui(delegate { progress.Width = progress.Parent.Width * done / s.Length; });
            stop.WaitOne(wait);
        }
        Ui(delegate {
            UnregisterHotKey(Handle, 2); UnregisterHotKey(Handle, 3);
            typing = false;
            status.Text = result + " (" + i + "/" + s.Length + ")";
        });
    }
    void Ui(Action a) { try { BeginInvoke(a); } catch (InvalidOperationException) { } }

    static char Neighbor(char c, Random r)
    {
        string[] rows = { "qwertyuıopğü", "asdfghjklşi", "zxcvbnmöç" };
        foreach (string row in rows)
        {
            int p = row.IndexOf(char.ToLower(c));
            if (p < 0) continue;
            int q = p == 0 ? 1 : p == row.Length - 1 ? p - 1 : p + (r.Next(2) == 0 ? -1 : 1);
            return char.IsUpper(c) ? char.ToUpper(row[q]) : row[q];
        }
        return c;
    }

    static void Emit(ushort vk, ushort scan, uint flags)
    {
        INPUT[] a = new INPUT[2];
        for (int n = 0; n < 2; n++)
        {
            a[n].type = 1;
            a[n].u.ki.vk = vk; a[n].u.ki.scan = scan;
            a[n].u.ki.flags = flags | (n == 1 ? 2u : 0u);
        }
        if (SendInput(2, a, Marshal.SizeOf(typeof(INPUT))) != 2) blocked = true;
    }
    static volatile bool blocked;
    static void Send(char c) { Emit(0, c, 4); }
    static void Key(ushort vk) { Emit(vk, 0, 0); }

    void LoadSettings()
    {
        try
        {
            string[] p = File.ReadAllText(settings).Split(new char[] { ';' });
            if (p.Length != 6) return;
            for (int n = 0; n < 3; n++) keys[n] = (Keys)int.Parse(p[n]);
            speed.Value = int.Parse(p[3]);
            human.Checked = bool.Parse(p[4]);
            typos.Checked = bool.Parse(p[5]);
        }
        catch (Exception) { }
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        stop.Set();
        try { File.WriteAllText(settings, (int)keys[0] + ";" + (int)keys[1] + ";" + (int)keys[2] + ";" + speed.Value + ";" + human.Checked + ";" + typos.Checked); }
        catch (Exception) { }
        base.OnFormClosing(e);
    }

    [STAThread]
    static void Main()
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        try { Application.Run(new HumanType()); }
        catch (Exception e) { MessageBox.Show(e.ToString(), "HumanType hata"); }
    }
}
