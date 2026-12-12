// PixelClick | Windows 10, .NET Framework. Optional per-user Startup shortcut.
// The only input read is the primary mouse button and, during a press, the
// visible cursor shape and offset from the press point. No history is kept.
using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

static class Native {
    [StructLayout(LayoutKind.Sequential)] internal struct CI {
        public int size, flags;
        public IntPtr cursor;
        public int x,y;
    }
    [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int button);
    [DllImport("user32.dll")] internal static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll")] internal static extern bool GetCursorInfo(ref CI state);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern IntPtr LoadCursor(IntPtr h,IntPtr id);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] internal static extern IntPtr LoadImage(IntPtr h,string file,int type,int w,int hgt,int flags);
    [DllImport("user32.dll",SetLastError=true)] internal static extern bool SetSystemCursor(IntPtr image,int id);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] internal static extern bool SystemParametersInfo(int action,int p,IntPtr data,int flags);
    internal static bool Visible(out CI state) {
        state = new CI(); state.size=Marshal.SizeOf(typeof(CI));
        return GetCursorInfo(ref state) && state.flags==1;
    }
    internal static bool Held() {
        int primary=GetSystemMetrics(23)!=0 ? 2 : 1;
        return GetAsyncKeyState(primary)<0;
    }
    internal static int CurrentRole(IntPtr cursor) {
        if(cursor!=IntPtr.Zero){
            if(cursor==LoadCursor(IntPtr.Zero,(IntPtr)32512))return 32512;
            if(cursor==LoadCursor(IntPtr.Zero,(IntPtr)32649))return 32649;
        }
        return 0;
    }
}

sealed class Feedback {
    public const int Pointer=32512, Link=32649;
    static readonly string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelCursors","Mini02");
    static readonly string[] Themes={"Lights","Frost","Retro"};
    const string Key=@"Control Panel\Cursors";
    int current, startX,startY;
    long pressedAt, releasedAt;
    bool released, grab, returning;
    string folder;
    public bool Active { get {return current!=0;} }
    public static string ActiveTheme(){
        using(RegistryKey k=Registry.CurrentUser.OpenSubKey(Key)){
            if(k==null)return null;
            for(int i=0;i<Themes.Length;i++){
                string dir=Path.Combine(Root,Themes[i]);
                if(L.MatchesScheme(k.GetValue("") as string,Themes[i])
                  && String.Equals(k.GetValue("Arrow") as string,Path.Combine(dir,"Arrow.ani"),StringComparison.OrdinalIgnoreCase)
                  && String.Equals(k.GetValue("Hand") as string,Path.Combine(dir,"Hand.cur"),StringComparison.OrdinalIgnoreCase))
                    return dir;
            }
        }
        return null;
    }
    static string FileName(int id,string phase){
        string name=id==Pointer ? "Arrow" : "Hand";
        return name+phase+(phase=="Up" || (id==Pointer && phase=="") ? ".ani":".cur");
    }
    public static bool Replace(string dir,int id,string phase){
        string file=Path.Combine(dir,FileName(id,phase));
        // LR_DEFAULTSIZE | LR_LOADFROMFILE. Unshared handle consumed by Windows.
        IntPtr image=Native.LoadImage(IntPtr.Zero,file,2,0,0,0x50);
        if(image==IntPtr.Zero)return false;
        return Native.SetSystemCursor(image,id);
    }
    public static void Refresh(){
        if(!Native.SystemParametersInfo(0x57,0,IntPtr.Zero,0))
            throw new InvalidOperationException(L.T("Не удалось перечитать указатели Windows.","Could not reload the Windows pointers."));
    }
    public void Reset(){
        if(!Active)return;
        try{
            if(folder!=ActiveTheme() || !Replace(folder,current,""))Refresh();
        }catch{Refresh();}
        current=0;folder=null;released=false;grab=false;returning=false;startX=startY=0;
    }
    public void Begin(int id,int x,int y,long now){
        Reset();
        if(id!=Pointer && id!=Link)return;
        string dir=ActiveTheme();
        if(dir==null)return;
        current=id;folder=dir;startX=x;startY=y;pressedAt=now;
        if(!Replace(folder,current,"Down")){
            Reset();throw new InvalidOperationException(L.T("Не удалось загрузить кадр нажатия.","Could not load the click frame."));
        }
    }
    public void Step(bool held,int x,int y,long now){
        if(!Active || returning)return;
        if(!held&&!released){released=true;releasedAt=Math.Max(now,pressedAt+58);}
        if(released){
            if(now<releasedAt)return;
            if(folder!=ActiveTheme()){Reset();return;}
            if(!Replace(folder,current,"Up")){Reset();return;}
            returning=true;releasedAt=now;
        }else if(!grab && (Math.Abs(x-startX)>=5 || Math.Abs(y-startY)>=5)){
            if(folder!=ActiveTheme()){Reset();return;}
            if(!Replace(folder,current,"Grab")){Reset();return;}
            grab=true;
        }
    }
    public void Advance(long now){
        if(Active && returning && now-releasedAt>=132)Reset();
    }
}

sealed class Tray : ApplicationContext {
    readonly Feedback fx=new Feedback();
    readonly NotifyIcon icon=new NotifyIcon();
    readonly System.Windows.Forms.Timer clock=new System.Windows.Forms.Timer();
    readonly Stopwatch time=Stopwatch.StartNew();
    readonly ToolStripMenuItem toggle=new ToolStripMenuItem(L.T("Пауза","Pause"));
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    bool prev,disposed;
    public Tray(){
        icon.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        icon.Text=L.T("Пиксель · Отклик на клик","PixelClick · Click feedback");
        menu.Items.Add(new ToolStripMenuItem(L.T("Пиксель · Отклик","PixelClick · Feedback")) { Enabled=false });
        toggle.Click+=delegate {Pause(clock.Enabled);};
        menu.Items.Add(toggle);
        var auto=new ToolStripMenuItem(L.T("Запускать при входе в Windows","Start when I sign in to Windows"));
        menu.Opening+=delegate {
            try {auto.Checked=new Startup().Enabled;}catch{auto.Checked=false;}
        };
        auto.Click+=delegate {
            try {
                var startup=new Startup();
                startup.Set(!startup.Enabled);
                auto.Checked=startup.Enabled;
            } catch(Exception ex){MessageBox.Show(ex.Message,"PixelClick");}
        };
        menu.Items.Add(auto);
        menu.Items.Add(L.T("Выход","Exit"),null,delegate {ExitThread();});
        icon.ContextMenuStrip=menu;
        icon.DoubleClick+=delegate {Pause(clock.Enabled);};
        icon.Visible=true;
        prev=Native.Held();
        clock.Interval=12;clock.Tick+=Tick;
        clock.Start();
    }
    void Pause(bool pause){
        clock.Stop();
        try{fx.Reset();}catch{pause=true;}
        prev=Native.Held();
        toggle.Text=pause?L.T("Продолжить","Resume"):L.T("Пауза","Pause");
        icon.Text=pause?L.T("Пиксель · Пауза","PixelClick · Paused"):L.T("Пиксель · Отклик на клик","PixelClick · Click feedback");
        if(!pause)clock.Start();
    }
    void Tick(object sender,EventArgs args){
        try{
            bool down=Native.Held();
            long now=time.ElapsedMilliseconds;
            if(down&&!prev){
                Native.CI c;
                if(Native.Visible(out c))fx.Begin(Native.CurrentRole(c.cursor),c.x,c.y,now);
            }
            prev=down;
            if(!fx.Active)return;
            Native.CI p;
            if(!Native.Visible(out p)){fx.Reset();return;}
            fx.Step(down,p.x,p.y,now);
            fx.Advance(now);
        }catch{
            Pause(true);
            icon.ShowBalloonTip(4000,L.T("Пиксель","PixelClick"),L.T("Отклик приостановлен. Проверь доступность файлов схемы «Мини».","Feedback paused. Check that the Mini cursor files are available."),ToolTipIcon.Warning);
        }
    }
    protected override void ExitThreadCore(){
        Cleanup();base.ExitThreadCore();
    }
    protected override void Dispose(bool disposing){
        if(disposing)Cleanup();base.Dispose(disposing);
    }
    void Cleanup(){
        if(disposed)return;
        disposed=true;
        clock.Stop();
        try{fx.Reset();}catch{ }
        finally{icon.Visible=false;icon.Dispose();clock.Dispose();menu.Dispose();}
    }
}

static class PixelClick {
    [STAThread] static void Main(){
        bool only;
        using(Mutex mutex=new Mutex(true,L.AppMutex,out only)){
            if(!only)return;
            Native.SetProcessDPIAware();
            if(Feedback.ActiveTheme()!=null)Feedback.Refresh();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(Tray tray=new Tray()){
                Application.Run(tray);
            }
            GC.KeepAlive(mutex);
        }
    }
}

