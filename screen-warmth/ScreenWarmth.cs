using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

using System.Diagnostics;
using System.Security.Principal;
[assembly:System.Reflection.AssemblyVersion("1.0.2.0")]
[assembly:System.Reflection.AssemblyFileVersion("1.0.2.0")]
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
    readonly string file = Path.Combine(root, "warmth.txt");
    readonly bool demo;
    readonly EventWaitHandle wake;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    int last = 70;
    bool paused, changed;
    Form options;
    static readonly string Scope = @"Local\ScreenWarmth102-" + WindowsIdentity.GetCurrent().User.Value;
    static EventWaitHandle stop, ack;
    static int pid = Process.GetCurrentProcess().Id;
    static string root = File.Exists(Path.Combine(Application.StartupPath,"portable.flag")) ?
        Application.StartupPath : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ScreenWarmth");
    [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int process);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    static bool Take(Mutex m,int ms)
    {
        try { return m.WaitOne(ms); } catch(AbandonedMutexException) { return true; }
    }
    static bool Marked(int id)
    {
        EventWaitHandle handle;
        if(!EventWaitHandle.TryOpenExisting(Scope+"-pid-"+id,out handle))return false;
        handle.Dispose();
        return true;
    }
    static string Hash(string file)
    {
        using(var sha=System.Security.Cryptography.SHA256.Create())
        using(var stream=File.OpenRead(file))return Convert.ToBase64String(sha.ComputeHash(stream));
    }
    static Process Primary()
    {
        var current=Process.GetCurrentProcess();
        foreach(var p in Process.GetProcessesByName(current.ProcessName))
        {
            try { if(p.Id!=pid && p.SessionId==current.SessionId && Marked(p.Id))return p; }
            catch(InvalidOperationException){}
            p.Dispose();
        }
        return null;
    }
    static int StopFilter(Mutex owner)
    {
        if(Take(owner,0))
        {
            owner.ReleaseMutex();
            foreach(var p in Process.GetProcessesByName("ScreenWarmth"))
            using(p)
            {
                try { if(p.Id!=pid && p.SessionId==Process.GetCurrentProcess().SessionId && !p.HasExited)return 4; }
                catch(InvalidOperationException){}
            }
            return 0;
        }
        using(var target=Primary())
        {
            stop.Set();
            if(Take(owner,3000)){owner.ReleaseMutex();return 0;}
            if(target==null)return 4;
            try
            {
                if(target.HasExited)return 0;
                if(!Marked(target.Id) || Hash(target.MainModule.FileName)!=Hash(Application.ExecutablePath))return 4;
                target.Kill();
                return target.WaitForExit(3000)?0:4;
            }
            catch(InvalidOperationException){return target.HasExited?0:4;}
        }
    }
    [STAThread]
    static int Main(string[] args)
    {
        bool test=Array.IndexOf(args,"--test")>=0;
        bool off=Array.IndexOf(args,"--off")>=0;
        try
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            if(test)using(var check=new ScreenWarmth(true,null))return check.Check();
            if(new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
                throw new Exception("Use a normal Windows session. Do not run as administrator.");
            using(var gate=new Mutex(false,Scope+"-launch"))
            using(var owner=new Mutex(false,Scope+"-owner"))
            using(var show=new EventWaitHandle(false,EventResetMode.AutoReset,Scope+"-show"))
            using(stop=new EventWaitHandle(false,EventResetMode.AutoReset,Scope+"-stop"))
            using(ack=new EventWaitHandle(false,EventResetMode.AutoReset,Scope+"-ack"))
            {
                if(!Take(gate,6500))throw new Exception("Another launch is busy. Retry in a few seconds.");
                try
                {
                    if(off)
                    {
                        int rc=StopFilter(owner);
                        if(rc!=0 && Array.IndexOf(args,"--quiet")<0)
                            MessageBox.Show("Could not verify shutdown. Check Task Manager for older copies or a different user.","Screen warmth");
                        return rc;
                    }
                    if(!Take(owner,80))
                    {
                        using(var p=Primary())if(p!=null)AllowSetForegroundWindow(p.Id);
                        ack.Reset();
                        show.Set();
                        bool seen=ack.WaitOne(1100);
                        if(!Take(owner,seen?150:2400)){
                            if(seen)return 0;
                            throw new Exception("Window unavailable. Run Turn off.cmd, then reopen.");
                        }
                    }
                    show.Reset();
                    stop.Reset();
                }
                finally {gate.ReleaseMutex();}
                try
                {
                    using(var marker=new EventWaitHandle(false,EventResetMode.ManualReset,Scope+"-pid-"+pid))
                    {
                        if(!MagInitialize())throw new Exception("Windows colour controls unavailable.");
                        try
                        {
                            using(var app=new ScreenWarmth(false,show))
                            {
                                app.hiddenStart=Array.IndexOf(args,"--hidden")>=0;
                                app.BeginSession();
                                Application.Run();
                                return app.result;
                            }
                        }
                        finally { MagUninitialize(); }
                    }
                }
                finally {owner.ReleaseMutex();}
            }
        }
        catch(Exception e)
        {
            if(!test && Array.IndexOf(args,"--quiet")<0)
                MessageBox.Show(e.Message+" Check for an older or elevated copy in Task Manager.","Screen warmth");
            return 2;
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
        menu.Items.Add("Reapply",null,delegate { paused=false;Apply(); });
        tray.ContextMenuStrip = menu;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray.Icon=Icon;
        tray.MouseClick += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) Reveal(); };
        tray.Visible = !demo;
        timer.Interval = 500;
        timer.Tick += delegate { Tick(); };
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
        if(!demo && GetForegroundWindow()!=Handle)tray.ShowBalloonTip(2500,"Screen warmth","Select Screen warmth on the taskbar.",ToolTipIcon.Info);
        slider.Focus();
    }

    void Set(int n)
    {
        paused = false;
        if (slider.Value == n) Apply();
        else slider.Value = n;
    }

    int result, ticks, retries, pending;
    bool dirty, conflict, ending;
    float[] owned;
    string wanted="Off";
    static bool Same(float[] a,float[] b)
    {
        if(a==null || b==null)return false;
        for(int i=0;i<25;i++)if(Math.Abs(a[i]-b[i])>.0001)return false;
        return true;
    }
    void Warn(string message)
    {
        status.Text=message;
        tray.Text=message;
    }
    bool Restore()
    {
        if(demo || owned==null)return true;
        var now=new float[25];
        if(!MagGetFullscreenColorEffect(now))return false;
        if(Same(now,owned) && !MagSetFullscreenColorEffect(original))return false;
        owned=null;
        return true;
    }
    void Apply() { UpdateFilter(true); }
    bool UpdateFilter(bool manual)
    {
        int n=paused?0:slider.Value;
        var target=n==0?original:Matrix(n);
        if(!demo)
        {
            var current=new float[25];
            bool ok=MagGetFullscreenColorEffect(current);
            if(ok && n!=0 && !Same(current,original) && !Same(current,owned))
            {
                if(!manual)
                {
                    conflict=true;
                    Warn("Other colour effect active. Use Reapply to take over.");
                    return false;
                }
                Array.Copy(current,original,25);
            }
            if(ok)ok=n==0?Restore():MagSetFullscreenColorEffect(target);
            if(!ok)
            {
                retries=4;
                Warn("Windows colour update failed. Retrying.");
                return false;
            }
            if(n!=0)owned=target;
        }
        conflict=false;
        retries=0;
        changed=n!=0;
        if(last!=slider.Value){last=slider.Value;dirty=true;}
        status.Text=tray.Text=paused?"Screen warmth paused":n==0?"Original colours":
            String.Format("Warmth {0}    Green {1:0}%    Blue {2:0}%",n,target[6]*100,target[12]*100);
        return true;
    }
    void Tick()
    {
        if(demo||ending)return;
        if(stop.WaitOne(0)){Close();return;}
        if(wake.WaitOne(0)){Reveal();ack.Set();}
        if(dirty)Save();
        if(retries>0 && --retries==0)UpdateFilter(false);
        Clock();
        ticks++;
        if(ticks%60==0 && !bound && wanted!="Off")Bind(wanted);
        if(pending>0)pending--;
        if(owned==null || conflict || (ticks%10!=0 && pending!=16 && pending!=1))return;
        var now=new float[25];
        if(!MagGetFullscreenColorEffect(now) || Same(now,owned))return;
        if(Same(now,original))UpdateFilter(false);
        else {conflict=true;Warn("Another colour effect is active. Use Reapply.");}
    }
    void BeginSession()
    {
        var handle=Handle;
        try
        {
            if(File.Exists(prefs))
            {
                string[] p=File.ReadAllLines(prefs);
                int x=int.Parse(p[1]),y=int.Parse(p[2]);
                if(x>=0 && x<1440 && y>=0 && y<1440 && x!=y){start=x;end=y;scheduled=bool.Parse(p[0]);}
                if(System.Text.RegularExpressions.Regex.IsMatch(p[3],@"^Ctrl \+ Alt \+ [A-Z]$"))wanted=p[3];
            }
        }catch{scheduled=false;}
        if(scheduled)Clock();else UpdateFilter(false);
        if(!Bind(wanted))Warn("Shortcut busy. Filter running. Retrying shortcut.");
        if(!hiddenStart){Show();slider.Focus();}
        timer.Start();
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        ending=true;
        timer.Stop();
        if(!Restore())result=5;
        if(dirty)Save();
        tray.Visible=false;
        base.OnFormClosing(e);
    }
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if(!demo)Application.ExitThread();
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Restore();
            if(bound && IsHandleCreated)UnregisterHotKey(Handle,hotId);
            timer.Dispose();

            tray.Visible = false;
            if (tray.ContextMenuStrip != null) tray.ContextMenuStrip.Dispose();
            tray.Dispose();
        }
        base.Dispose(disposing);
    }

    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    string prefs = Path.Combine(root,"settings.txt");
    string startup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"ScreenWarmth-login.lnk");
    string keyName = "Off";
    int start = 1200, end = 420;
    bool scheduled, bound, hiddenStart;
    bool? previous;
    static bool Night(int now,int a,int b) { return a<b ? now>=a && now<b : now>=a || now<b; }
    void Clock()
    {
        if(!scheduled || retries>0 || conflict)return;
        bool night=Night((int)DateTime.Now.TimeOfDay.TotalMinutes,start,end);
        if(previous==night)return;
        paused=!night;
        if(UpdateFilter(false))previous=night;
    }
    static void Write(string name,string data)
    {
        string temp=name+"."+Guid.NewGuid().ToString("N");
        try
        {
            File.WriteAllText(temp,data);
            if(File.Exists(name))File.Replace(temp,name,null);
            else File.Move(temp,name);
        }
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    void Save()
    {
        if(demo)return;
        dirty=false;
        try
        {
            Directory.CreateDirectory(root);
            Write(file,last.ToString());
            Write(prefs,String.Join(Environment.NewLine,new string[]{scheduled.ToString(),start.ToString(),end.ToString(),wanted}));
        }
        catch{if(!ending)Warn("Could not save. Check the settings folder.");}
    }
    int hotId=1;
    bool Bind(string k)
    {
        if(bound && keyName==k)return true;
        int next=3-hotId;
        if(k!="Off" && !RegisterHotKey(Handle,next,0x4003,(uint)k[k.Length-1]))return false;
        if(bound)UnregisterHotKey(Handle,hotId);
        hotId=next;
        bound=k!="Off";
        keyName=k;
        return true;
    }
    protected override void WndProc(ref Message m)
    {
        if(m.Msg==0x7e || m.Msg==0x218 || m.Msg==0x2b1)pending=20;
        if(m.Msg==0x312 && m.WParam.ToInt32()==hotId){paused=!paused;Apply();return;}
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
            bool initialLogin=login.Checked;
            var auto=new CheckBox{Text="Use filter daily during these hours",Checked=scheduled,Left=18,Top=50,Width=364};
            var a=new DateTimePicker{Format=DateTimePickerFormat.Custom,CustomFormat="HH:mm",ShowUpDown=true,Value=DateTime.Today.AddMinutes(start),Left=20,Top=86,Width=130};
            var b=new DateTimePicker{Format=a.Format,CustomFormat=a.CustomFormat,ShowUpDown=true,Value=DateTime.Today.AddMinutes(end),Left=200,Top=86,Width=130};
            var keys=new ComboBox{Left=190,Top=139,Width=180,DropDownStyle=ComboBoxStyle.DropDownList};
            keys.Items.Add("Off");
            for(char c='A';c<='Z';c++)keys.Items.Add("Ctrl + Alt + "+c);
            keys.SelectedItem=wanted;
            var save=new Button{Text="Save",Left=250,Top=194,Width=120,Height=36};
            f.Controls.AddRange(new Control[]{login,auto,a,b,keys,save,new Label{Text="to",Left=162,Top=90,Width=35},new Label{Text="Pause / resume",Left=20,Top=143,Width=160}});
            using(var g=f.CreateGraphics())f.Scale(new SizeF(g.DpiX/96f,g.DpiY/96f));
            save.Click+=delegate{
                int x=(int)a.Value.TimeOfDay.TotalMinutes,y=(int)b.Value.TimeOfDay.TotalMinutes;
                if(auto.Checked && x==y){MessageBox.Show("Choose two different times.");return;}
                string oldKey=keyName;
                if((string)keys.SelectedItem!=wanted && !Bind((string)keys.SelectedItem)){MessageBox.Show("Shortcut unavailable. Choose another letter.");return;}
                try{
                    if(login.Checked!=initialLogin){
                        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                        dynamic link=shell.CreateShortcut(startup);
                        if(File.Exists(startup) && !String.Equals((string)link.TargetPath,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))
                            throw new Exception("Another copy owns the login shortcut. Disable startup there first.");
                        if(login.Checked){link.TargetPath=Application.ExecutablePath;link.Arguments="--hidden";link.Save();}
                        else File.Delete(startup);
                    }
                }catch(Exception e){Bind(oldKey);MessageBox.Show(f,e.Message);return;}
                wanted=(string)keys.SelectedItem;
                bool update=scheduled!=auto.Checked || start!=x || end!=y;
                scheduled=auto.Checked;start=x;end=y;
                if(update){previous=null;if(scheduled)Clock();}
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
