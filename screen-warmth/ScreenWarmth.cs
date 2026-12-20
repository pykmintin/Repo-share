using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

class ScreenWarmth : Form
{
    [DllImport("Magnification.dll")] static extern bool MagInitialize();
    [DllImport("Magnification.dll")] static extern bool MagUninitialize();
    [DllImport("Magnification.dll")] static extern bool MagGetFullscreenColorEffect([Out] float[] data);
    [DllImport("Magnification.dll")] static extern bool MagSetFullscreenColorEffect(float[] data);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    readonly NotifyIcon tray = new NotifyIcon();
    readonly TrackBar slider = new TrackBar();
    readonly Label status = new Label();
    readonly float[] original = new float[25];
    readonly string file = Path.Combine(Application.StartupPath, "warmth.txt");
    readonly bool demo;
    readonly EventWaitHandle wake;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    int last = 70;
    bool paused, changed;
    Form options;
    readonly EventWaitHandle stop = new EventWaitHandle(false,EventResetMode.AutoReset,"ScreenWarmthStop3");
    static int StopFilter()
    {
        using(var request=new EventWaitHandle(false,EventResetMode.AutoReset,"ScreenWarmthStop3"))
        {
            var current=System.Diagnostics.Process.GetCurrentProcess();
            foreach(var p in System.Diagnostics.Process.GetProcessesByName(current.ProcessName))
            {
                if(p.Id==current.Id || p.SessionId!=current.SessionId || !String.Equals(p.MainModule.FileName,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))continue;
                request.Set();
                if(!p.WaitForExit(2500) && !p.HasExited){p.Kill();if(!p.WaitForExit(3000))return 1;}
            }
        }
        return 0;
    }

    [STAThread]
    static int Main(string[] args)
    {
        if(Array.IndexOf(args,"--off")>=0)return StopFilter();
        bool test = Array.IndexOf(args, "--test") >= 0;
        bool first;
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        using (var signal = new EventWaitHandle(false, EventResetMode.AutoReset,
            test ? "ScreenWarmthTest2" : "ScreenWarmthShow2", out first))
        {
            if (!first) { signal.Set(); return 0; }
            if (!test && System.Diagnostics.Process.GetProcessesByName("ScreenWarmth").Length > 1)
            {
                MessageBox.Show("Close the older Screen warmth window first to avoid stacking filters.");
                return 1;
            }
            if (!test && !MagInitialize()) { MessageBox.Show("Windows colour controls unavailable."); return 1; }
            try
            {
                using (var app = new ScreenWarmth(test, signal))
                {
                    if (test) return app.Check();
                    app.hiddenStart=Array.IndexOf(args,"--hidden")>=0;
                    Application.Run(app);
                }
                return 0;
            }
            catch (Exception e)
            {
                if (!test) MessageBox.Show(e.Message, "Screen warmth");
                return 2;
            }
            finally { if (!test) MagUninitialize(); }
        }
    }

    static float[] Matrix(int level)
    {
        float green = level <= 70 ? 1f - .45f * level / 70 : .55f - .45f * (level - 70) / 30;
        float blue = Math.Max(0, 1f - level / 70f);
        return new float[] {1,0,0,0,0, 0,green,0,0,0, 0,0,blue,0,0, 0,0,0,1,0, 0,0,0,0,1};
    }

    ScreenWarmth(bool test, EventWaitHandle signal)
    {
        demo = test;
        wake = signal;
        if (!demo && !MagGetFullscreenColorEffect(original)) throw new Exception("Cannot read existing colours.");
        if (!demo && File.Exists(file))
        {
            int n;
            if (int.TryParse(File.ReadAllText(file), out n) && n >= 0 && n <= 100) last = n;
        }
        Text = "Screen warmth";
        AutoScaleMode = AutoScaleMode.None;
        Font = new Font("Segoe UI", 10, GraphicsUnit.Point);
        BackColor = Color.FromArgb(32,30,29);
        ForeColor = Color.WhiteSmoke;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(500,305);
        status.SetBounds(22,16,460,32);
        status.ForeColor = Color.PeachPuff;
        Controls.Add(status);
        slider.SetBounds(15,55,470,46);
        slider.Maximum = 100;
        slider.TickFrequency = 10;
        slider.AccessibleName = "Warmth";
        slider.Value = last;
        slider.ValueChanged += delegate { paused = false; Apply(); };
        Controls.Add(slider);
        Caption("Original",22,102,130);
        Caption("Deeper amber",375,102,125);
        AddButton("Original",22,delegate { Set(0); });
        AddButton("Amber 70",176,delegate { Set(70); });
        AddButton("Hide in tray",330,HidePanel);
        Caption("X restores colours and quits. Minimise to keep filtering.",22,207,472);
        AddButton("Settings",176,Options);
        foreach(Control ctl in Controls)if(ctl is Button && ctl.Text=="Settings")ctl.Top=249;
        using (var graphics = CreateGraphics()) Scale(new SizeF(graphics.DpiX/96f,graphics.DpiY/96f));
        var menu = new ContextMenuStrip();
        menu.Items.Add("Show slider",null,delegate { Reveal(); });
        menu.Items.Add("Pause / resume",null,delegate { paused = !paused; Apply(); });
        menu.Items.Add("Amber 70",null,delegate { Set(70); });
        menu.Items.Add("Restore colours and exit",null,delegate { BeginInvoke(new Action(Close)); });
        tray.ContextMenuStrip = menu;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray.Icon=Icon;
        tray.MouseClick += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) Reveal(); };
        tray.Visible = !demo;
        timer.Interval = 500;
        timer.Tick += delegate { if(stop.WaitOne(0)){Close();return;} if (wake.WaitOne(0)) Reveal(); Clock(); };
        timer.Start();
        Shown += delegate {
            if(!demo && File.Exists(prefs)){
                try{
                    string[] p=File.ReadAllLines(prefs);
                    int x=int.Parse(p[1]),y=int.Parse(p[2]);
                    if(x>=0 && x<1440 && y>=0 && y<1440 && x!=y){start=x;end=y;scheduled=bool.Parse(p[0]);}
                    if(System.Text.RegularExpressions.Regex.IsMatch(p[3],@"^Ctrl \+ Alt \+ [A-Z]$") && !Bind(p[3]))
                        MessageBox.Show("Shortcut unavailable. Choose another in Settings.");
                }catch{scheduled=false;}
            }
            if(scheduled)Clock();else Apply();
            slider.Focus();
            if(hiddenStart)BeginInvoke(new Action(Hide));
        };
        Resize += delegate { if (WindowState == FormWindowState.Minimized && IsHandleCreated) BeginInvoke(new Action(delegate { if(WindowState==FormWindowState.Minimized)HidePanel(); })); };
    }

    void Caption(string text,int x,int y,int width)
    {
        var label = new Label { Text = text };
        label.SetBounds(x,y,width,36);
        Controls.Add(label);
    }

    void AddButton(string text,int x,Action action)
    {
        var button = new Button { Text=text, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(63,56,50) };
        button.SetBounds(x,145,146,40);
        button.Click += delegate { action(); };
        Controls.Add(button);
    }

    void HidePanel()
    {
        if(options!=null && !options.IsDisposed)options.Close();
        Hide();
        WindowState=FormWindowState.Normal;
    }
    void Reveal()
    {
        if(options!=null && !options.IsDisposed)options.Close();
        WindowState=FormWindowState.Normal;
        if(!Screen.FromPoint(Cursor.Position).WorkingArea.Contains(Bounds))CenterToScreen();
        Show();
        BringToFront();
        Activate();
        slider.Focus();
    }

    void Set(int n)
    {
        paused = false;
        if (slider.Value == n) Apply();
        else slider.Value = n;
    }

    void Apply()
    {
        int n = paused ? 0 : slider.Value;
        float[] m = n == 0 ? original : Matrix(n);
        if (!demo && !MagSetFullscreenColorEffect(m))
        {
            status.Text = tray.Text = "Filter failed. Try again or exit.";
            Reveal();
            return;
        }
        changed = n != 0;
        last = slider.Value;
        status.Text = tray.Text = paused ? "Screen warmth paused" : n == 0 ? "Original colours" :
            String.Format("Warmth {0}    Green {1:0}%    Blue {2:0}%",n,m[6]*100,m[12]*100);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        timer.Stop();
        tray.Visible=false;
        if (!demo && changed && !MagSetFullscreenColorEffect(original))
            MessageBox.Show("Windows could not restore colours. Sign out if the filter remains.");
        changed = false;
        Save();
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (!demo && changed) MagSetFullscreenColorEffect(original);
            if(bound && IsHandleCreated)UnregisterHotKey(Handle,1);
            timer.Dispose();
            stop.Dispose();
            tray.Visible = false;
            if (tray.ContextMenuStrip != null) tray.ContextMenuStrip.Dispose();
            tray.Dispose();
        }
        base.Dispose(disposing);
    }

    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    string prefs = Path.Combine(Application.StartupPath,"settings.txt");
    string startup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"ScreenWarmth-login.lnk");
    string keyName = "Off";
    int start = 1200, end = 420;
    bool scheduled, bound, hiddenStart;
    bool? previous;
    static bool Night(int now,int a,int b) { return a<b ? now>=a && now<b : now>=a || now<b; }
    void Clock()
    {
        if (!scheduled) return;
        bool night=Night((int)DateTime.Now.TimeOfDay.TotalMinutes,start,end);
        if (previous==night) return;
        previous=night;
        paused=!night;
        Apply();
    }
    void Save()
    {
        if(demo)return;
        try{
            File.WriteAllText(file,last.ToString());
            File.WriteAllLines(prefs,new string[]{scheduled.ToString(),start.ToString(),end.ToString(),keyName});
        } catch { MessageBox.Show("Settings could not be saved. Choose a writable folder."); }
    }
    bool Bind(string k)
    {
        if(bound && keyName==k)return true;
        if(k!="Off" && !RegisterHotKey(Handle,2,0x4003,(uint)k[k.Length-1]))return false;
        if(bound)UnregisterHotKey(Handle,1);
        bound=false;
        if(k!="Off"){
            UnregisterHotKey(Handle,2);
            bound=RegisterHotKey(Handle,1,0x4003,(uint)k[k.Length-1]);
            if(!bound)return false;
        }
        keyName=k;
        return true;
    }
    protected override void WndProc(ref Message m)
    {
        if(m.Msg==0x312 && m.WParam.ToInt32()==1){paused=!paused;Apply();return;}
        base.WndProc(ref m);
    }
    void Options()
    {
        if(options!=null && !options.IsDisposed){options.Activate();return;}
        var f=new Form();
        options=f;
        {
            f.Text="Screen warmth settings";
            f.Font=Font;
            f.FormBorderStyle=FormBorderStyle.FixedDialog;
            f.StartPosition=FormStartPosition.CenterParent;
            f.MinimizeBox=f.MaximizeBox=false;
            f.ClientSize=new Size(400,250);
            var login=new CheckBox{Text="Start hidden when I sign in",Checked=File.Exists(startup),Left=18,Top=12,Width=364};
            var auto=new CheckBox{Text="Use filter daily during these hours",Checked=scheduled,Left=18,Top=50,Width=364};
            var a=new DateTimePicker{Format=DateTimePickerFormat.Custom,CustomFormat="HH:mm",ShowUpDown=true,Value=DateTime.Today.AddMinutes(start),Left=20,Top=86,Width=130};
            var b=new DateTimePicker{Format=a.Format,CustomFormat=a.CustomFormat,ShowUpDown=true,Value=DateTime.Today.AddMinutes(end),Left=200,Top=86,Width=130};
            var keys=new ComboBox{Left=190,Top=139,Width=180,DropDownStyle=ComboBoxStyle.DropDownList};
            keys.Items.Add("Off");
            for(char c='A';c<='Z';c++)keys.Items.Add("Ctrl + Alt + "+c);
            keys.SelectedItem=keyName;
            var save=new Button{Text="Save",Left=250,Top=194,Width=120,Height=36};
            f.Controls.AddRange(new Control[]{login,auto,a,b,keys,save,new Label{Text="to",Left=162,Top=90,Width=35},new Label{Text="Pause / resume",Left=20,Top=143,Width=160}});
            using(var g=f.CreateGraphics())f.Scale(new SizeF(g.DpiX/96f,g.DpiY/96f));
            save.Click+=delegate{
                int x=(int)a.Value.TimeOfDay.TotalMinutes,y=(int)b.Value.TimeOfDay.TotalMinutes;
                if(auto.Checked && x==y){MessageBox.Show("Choose two different times.");return;}
                if(!Bind((string)keys.SelectedItem)){MessageBox.Show("Shortcut unavailable. Choose another letter.");return;}
                try{
                    if(login.Checked || File.Exists(startup)){
                        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                        dynamic link=shell.CreateShortcut(startup);
                        if(File.Exists(startup) && !String.Equals((string)link.TargetPath,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))
                            throw new Exception("Another copy owns the login shortcut. Disable startup there first.");
                        if(login.Checked){link.TargetPath=Application.ExecutablePath;link.Arguments="--hidden";link.Save();}
                        else File.Delete(startup);
                    }
                }catch(Exception e){MessageBox.Show(e.Message);return;}
                bool update=scheduled!=auto.Checked || start!=x || end!=y;
                scheduled=auto.Checked;start=x;end=y;
                if(update){previous=null;if(scheduled)Clock();else{paused=false;Apply();}}
                Save();f.Close();
            };
            f.Show(this);
        }
    }
    int Check()
    {
        if(!Night(1200,1200,420)||Night(420,1200,420)||!Night(0,1200,420)||Night(600,1200,420)||!Night(500,400,600)||Night(600,400,600))return 8;
        float[] prior = Matrix(0);
        for (int i=0;i<=100;i++)
        {
            var m = Matrix(i);
            if (m[6]>prior[6] || m[12]>prior[12] || m[6]<0 || m[12]<0 || (i>=70 && m[12]!=0)) return 3;
            prior=m;
        }
        Set(70);
        if (!changed || Math.Abs(Matrix(70)[6]-.55f)>.0001) return 4;
        tray.ContextMenuStrip.Items[1].PerformClick();
        if (changed || !paused) return 5;
        tray.ContextMenuStrip.Items[1].PerformClick();
        if (!changed || paused) return 6;
        Set(0);
        if(changed)return 7;
        Show();
        Application.DoEvents();
        Options();
        if(!Enabled || !options.Visible)return 9;
        HidePanel();
        if(Visible || !options.IsDisposed)return 10;
        Reveal();
        if(!Visible || !Enabled || WindowState!=FormWindowState.Normal)return 11;
        WindowState=FormWindowState.Minimized;
        Application.DoEvents();
        if(Visible)return 12;
        Reveal();
        Options();
        tray.ContextMenuStrip.Items[3].PerformClick();
        Application.DoEvents();
        return IsDisposed ? 0 : 13;
    }
}
