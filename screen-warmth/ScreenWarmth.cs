﻿using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

using System.Diagnostics;
using System.Security.Principal;
[assembly:DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
[assembly:System.Reflection.AssemblyVersion("1.0.4.0")]
[assembly:System.Reflection.AssemblyFileVersion("1.0.4.0")]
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
    [DllImport("advapi32.dll",SetLastError=true)]
    static extern bool GetTokenInformation(IntPtr token,int info,out int elevated,int size,out int length);
    [DllImport("wtsapi32.dll")] static extern bool WTSRegisterSessionNotification(IntPtr window,int flags);
    [DllImport("wtsapi32.dll")] static extern bool WTSUnRegisterSessionNotification(IntPtr window);
    static bool Elevated()
    {
        using(var identity=WindowsIdentity.GetCurrent())
        {
            int value,length;
            if(!GetTokenInformation(identity.Token,20,out value,4,out length))throw new System.ComponentModel.Win32Exception();
            return value!=0;
        }
    }
    static void CheckOlder()
    {
        int session=Process.GetCurrentProcess().SessionId;
        foreach(var p in Process.GetProcessesByName("ScreenWarmth"))
        using(p)
        {
            try
            {
                if(p.Id==pid || p.SessionId!=session || p.HasExited || Marked(p.Id))continue;
                var v=p.MainModule.FileVersionInfo;
                if(v.FileMajorPart<1 || (v.FileMajorPart==1 && v.FileMinorPart==0 && v.FileBuildPart<2))
                    throw new IOException("Exit the earlier Screen Warmth version before starting this one.");
            }
            catch(InvalidOperationException){}
        }
    }
    static int ExitStatus(Process p)
    {
        if(p==null || !p.WaitForExit(2500))return 4;
        return p.ExitCode==0?0:5;
    }
    static void Migrate()
    {
        if(root==Application.StartupPath)return;
        foreach(string name in new string[]{"warmth.txt","settings.txt"})
        {
            string from=Path.Combine(Application.StartupPath,name),to=Path.Combine(root,name);
            try
            {
                if(File.Exists(to) || !File.Exists(from) || new FileInfo(from).Length>512)continue;
                string[] lines=File.ReadAllLines(from);
                int n;
                if(name=="warmth.txt"){
                    if(lines.Length!=1 || !int.TryParse(lines[0],out n) || n<0 || n>100)continue;
                }else if(lines.Length!=4)continue;
                Directory.CreateDirectory(root);
                File.Copy(from,to,false);
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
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
            if(target!=null){var handle=target.Handle;}
            stop.Set();
            if(Take(owner,3000)){owner.ReleaseMutex();return ExitStatus(target); }
            if(target==null)return 4;
            try
            {
                if(target.HasExited)return ExitStatus(target);
                if(!Marked(target.Id) || Hash(target.MainModule.FileName)!=Hash(Application.ExecutablePath))return 4;
                target.Kill();
                return target.WaitForExit(3000)?5:4;
            }
            catch(InvalidOperationException){return target.HasExited?ExitStatus(target):4;}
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
            if(Elevated())
                throw new Exception("Use a normal Windows session. Do not run as administrator.");
            using(var gate=new Mutex(false,Scope+"-launch"))
            using(var owner=new Mutex(false,Scope+"-owner"))
            using(var show=new EventWaitHandle(false,EventResetMode.AutoReset,Scope+"-show"))
            using(stop=new EventWaitHandle(false,EventResetMode.AutoReset,Scope+"-stop"))
            using(ack=new EventWaitHandle(false,EventResetMode.AutoReset,Scope+"-ack"))
            {
                if(!Take(gate,11000))throw new Exception("Another launch is busy. Retry in a few seconds.");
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
                        bool seen=ack.WaitOne(2500);
                        if(!Take(owner,seen?150:5000)){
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
                        CheckOlder();
                        Migrate();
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
        float blue = level == 39 ? .45f : Math.Max(0, 1f - level / 70f);
        return new float[] {1,0,0,0,0, 0,green,0,0,0, 0,0,blue,0,0, 0,0,0,1,0, 0,0,0,0,1};
    }

    ScreenWarmth(bool test, EventWaitHandle signal)
    {
        demo = test;
        wake = signal;
        Array.Copy(Matrix(0),original,25);
        if(demo)simulated=Matrix(0);
        if (!demo && File.Exists(file))
        {
            int n;
            if (int.TryParse(File.ReadAllText(file), out n) && n >= 0 && n <= 100) last = n;
        }
        Text = "Screen warmth 1.0.4";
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
        AddButton("Medium",176,delegate { Set(39); });
        AddButton("Amber 70",330,delegate { Set(70); });
        Caption("X restores colours and quits. Minimise to keep filtering.",22,207,472);
        AddButton("Hide in tray",99,HidePanel);
        AddButton("Settings",253,Options);
        foreach(Control ctl in Controls)if(ctl is Button && (ctl.Text=="Settings" || ctl.Text=="Hide in tray"))ctl.Top=249;
        using (var graphics = CreateGraphics()) Scale(new SizeF(graphics.DpiX/96f,graphics.DpiY/96f));
        var menu = new ContextMenuStrip();
        menu.Items.Add("Show slider",null,delegate { Reveal(); });
        menu.Items.Add("Pause / resume",null,delegate { paused = !paused; Apply(); });
        menu.Items.Add("Original",null,delegate { Set(0); });
        menu.Items.Add("Medium",null,delegate { Set(39); });
        menu.Items.Add("Amber 70",null,delegate { Set(70); });
        menu.Items.Add("Restore colours and exit",null,delegate { BeginInvoke(new Action(Close)); });
        menu.Items.Add("Reapply",null,delegate { paused=false;UpdateFilter(true); });
        menu.Items.Add("Clear leftover warmth",null,delegate {
            var now=new float[25];
            if(!ReadEffect(now) || !IsWarm(now)){Warn("No matching warmth effect detected.");return;}
            if(MessageBox.Show(this,"Clear the current amber matrix and pause filtering?","Screen warmth",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            var check=new float[25];
            if(ReadEffect(check) && Same(check,now)){owned=now;paused=true;Apply();}
        });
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
        string tooltip="Level "+slider.Value+" | "+message;
        tray.Text=tooltip.Substring(0,Math.Min(63,tooltip.Length));
    }
    float[] simulated;
    int failReads, failWrites, cleanPolls;
    bool registered;
    readonly string failedFile=Path.Combine(root,"restore-failed");
    bool ReadEffect(float[] output)
    {
        if(simulated==null)return MagGetFullscreenColorEffect(output);
        if(failReads>0){failReads--;return false;}
        Array.Copy(simulated,output,25);
        return true;
    }
    bool SetEffect(float[] value)
    {
        if(simulated==null)return MagSetFullscreenColorEffect(value);
        if(failWrites>0){failWrites--;return false;}
        simulated=(float[])value.Clone();
        return true;
    }
    static bool IsWarm(float[] value)
    {
        for(int i=1;i<=100;i++)if(Same(value,Matrix(i)))return true;
        return false;
    }
    void Notify(string message)
    {
        Warn(message);
        if(!demo && tray.Visible)tray.ShowBalloonTip(4000,"Screen warmth",message,ToolTipIcon.Warning);
    }
    void YieldColour()
    {
        cleanPolls=0;
        if(!conflict)Notify("Another colour effect is active. Waiting for it to clear.");
        conflict=true;
    }
    bool Restore()
    {
        if(owned==null)return true;
        var now=new float[25];
        if(!ReadEffect(now))return false;
        if(Same(now,owned) && !SetEffect(original))return false;
        owned=null;
        return true;
    }
    bool FinishEffect()
    {
        return Restore() || Restore();
    }
    void Apply(){UpdateFilter(false);}
    bool UpdateFilter(bool takeover)
    {
        int n=paused?0:slider.Value;
        if(last!=slider.Value){last=slider.Value;dirty=true;}
        var target=n==0?original:Matrix(n);
        var current=new float[25];
        bool ok=ReadEffect(current);
        if(ok && n!=0 && !Same(current,owned) && !Same(current,original))
        {
            if(!takeover){YieldColour();return false;}
        }
        if(ok)ok=n==0?Restore():SetEffect(target);
        if(!ok)
        {
            retries=4;
            Warn("Windows colour update failed. Retrying.");
            return false;
        }
        if(n!=0)owned=target;
        conflict=false;
        cleanPolls=0;
        retries=0;
        changed=n!=0;
        status.Text=tray.Text=paused?"Screen warmth paused":n==0?"Original colours":
            String.Format("Warmth {0}    Green {1:0}%    Blue {2:0}%",n,target[6]*100,target[12]*100);
        return true;
    }
    void PollEffect()
    {
        if(owned==null && !conflict)return;
        var now=new float[25];
        if(!ReadEffect(now)){cleanPolls=0;return;}
        bool ours=Same(now,owned);
        if(!Same(now,original) && !ours){YieldColour();return;}
        if(conflict)
        {
            if(++cleanPolls<2)return;
            conflict=false;
            cleanPolls=0;
            if(scheduled && previous!=Night(CurrentMinute(),start,end)){Clock();return;}
            UpdateFilter(false);
        }
        else if(!ours)UpdateFilter(false);
    }
    void Tick()
    {
        if(ending)return;
        if(!demo)
        {
            if(stop.WaitOne(0)){Close();return;}
            if(wake.WaitOne(0)){Reveal();ack.Set();}
            if(dirty)Save();
        }
        if(retries>0 && --retries==0)UpdateFilter(false);
        Clock();
        ticks++;
        if(!demo && ticks%60==0 && !bound && wanted!="Off" && Bind(wanted))tray.Text=status.Text="Shortcut restored. Warmth "+slider.Value;
        if(pending>0)pending--;
        if(ticks%6==0 || pending==16 || pending==1)PollEffect();
    }
    void BeginSession()
    {
        var handle=Handle;
        registered=WTSRegisterSessionNotification(handle,0);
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
        if(File.Exists(failedFile)){
            Notify("Last restore failed. Check colours before continuing.");
            try{File.Delete(failedFile);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        if(!hiddenStart){Show();slider.Focus();}
        timer.Start();
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        ending=true;
        timer.Stop();
        if(registered){WTSUnRegisterSessionNotification(Handle);registered=false;}
        if(!FinishEffect()){
            result=5;
            if(!demo)try{Directory.CreateDirectory(root);Write(failedFile,"5");}catch(IOException){}catch(UnauthorizedAccessException){}
        }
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
        bool night=Night(CurrentMinute(),start,end);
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
    int testMinute=0;
    int CurrentMinute(){return demo?testMinute:(int)DateTime.Now.TimeOfDay.TotalMinutes;}
    int TestEngine()
    {
        var normal=Matrix(0);
        var amber=Matrix(70);
        var other=Matrix(0);
        other[12]=.81f;
        for(int level=0;level<=100;level++)
        {
            Set(level);
            if(!Same(simulated,Matrix(level)))return 20;
        }
        Set(70);
        simulated=normal;
        PollEffect();
        if(!Same(simulated,amber))return 21;
        simulated=other;
        PollEffect();
        if(!conflict || !Restore() || !Same(simulated,other))return 22;
        Set(60);
        if(!Same(simulated,other) || !conflict)return 23;
        simulated=normal;
        PollEffect();
        if(!conflict || !Same(simulated,normal))return 24;
        PollEffect();
        if(conflict || !Same(simulated,Matrix(60)))return 25;
        scheduled=true;
        testMinute=720;
        Clock();
        if(!Same(simulated,normal))return 26;
        simulated=other;
        testMinute=1210;
        Clock();
        if(!conflict || previous!=false)return 27;
        simulated=normal;
        for(int i=0;i<12;i++)Tick();
        if(previous!=true || conflict || !Same(simulated,Matrix(60)))return 28;
        testMinute=720;
        failWrites=1;
        Clock();
        if(previous!=true || retries==0)return 29;
        for(int i=0;i<5;i++)Tick();
        if(previous!=false || !Same(simulated,normal))return 30;
        scheduled=false;
        Set(70);
        failReads=1;
        if(!FinishEffect() || !Same(simulated,normal))return 31;
        Set(70);
        failWrites=2;
        if(FinishEffect() || !Same(simulated,amber))return 32;
        if(!FinishEffect() || !Same(simulated,normal))return 33;
        simulated=amber;
        if(!IsWarm(simulated) || IsWarm(other))return 34;
        simulated=normal;
        Set(0);
        return 0;
    }
    int Check()
    {
        if(!Night(1200,1200,420)||Night(420,1200,420)||!Night(0,1200,420)||Night(600,1200,420)||!Night(500,400,600)||Night(600,400,600))return 8;
        int code=TestEngine();
        if(code!=0)return code;
        float[] prior = Matrix(0);
        for (int i=0;i<=100;i++)
        {
            var m = Matrix(i);
            if (m[6]>prior[6] || m[12]>prior[12] || m[6]<0 || m[12]<0 || (i>=70 && m[12]!=0)) return 3;
            prior=m;
        }
        Set(70);
        if (!changed || Math.Abs(Matrix(70)[6]-.55f)>.0001 || Matrix(70)[12]!=0 || Math.Abs(Matrix(39)[12]-.45f)>.0001 || Matrix(0)[12]!=1f) return 4;
        tray.ContextMenuStrip.Items[1].PerformClick();
        if (changed || !paused) return 5;
        tray.ContextMenuStrip.Items[1].PerformClick();
        if (!changed || paused) return 6;
        Set(0);
        if(changed)return 7;
        Show();
        Application.DoEvents();
        foreach(string label in new string[]{"Original","Medium","Amber 70"})
        {
            Button button=null;
            foreach(Control ctl in Controls)if(ctl is Button && ctl.Text==label)button=(Button)ctl;
            if(button==null || !button.Visible)return 35;
            button.PerformClick();
            int level=label=="Original"?0:label=="Medium"?39:70;
            if(slider.Value!=level || !Same(simulated,Matrix(level)))return 36;
            bool clicked=false;
            foreach(ToolStripItem item in tray.ContextMenuStrip.Items)if(item.Text==label){item.PerformClick();clicked=true;break;}
            if(!clicked || slider.Value!=level || !Same(simulated,Matrix(level)))return 37;
        }
        Set(0);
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
        foreach(ToolStripItem item in tray.ContextMenuStrip.Items)if(item.Text=="Restore colours and exit"){item.PerformClick();break;}
        Application.DoEvents();
        return IsDisposed ? 0 : 13;
    }
}
