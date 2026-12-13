using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class Startup {
    readonly string link, app;
    public Startup():this(Environment.GetFolderPath(Environment.SpecialFolder.Startup),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelCursors","Mini02","PixelClick.exe")) {}
    internal Startup(string folder,string exe) {
        if(!Path.IsPathRooted(exe))throw new IOException(L.T("Недоступен профиль Windows.","The Windows user profile is unavailable."));
        link=Path.IsPathRooted(folder)?Path.Combine(folder,"PixelClick.lnk"):null;
        app=exe;
    }
    public string ProgramPath {get{return app;}}
    bool ReadOrCreate(bool create) {
        if(link==null)throw new IOException(L.T("Недоступна папка автозагрузки.","The Startup folder is unavailable."));
        if(!create && !File.Exists(link))return false;
        if(create && File.Exists(link))throw new IOException(L.T("Имя ярлыка уже занято.","A shortcut with this name already exists."));
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
        try {
            dynamic shortcut=shell.CreateShortcut(link);
            try {
                if(create) {
                    shortcut.TargetPath=app;
                    shortcut.WorkingDirectory=Path.GetDirectoryName(app);
                    shortcut.Description="PixelClick";
                    shortcut.Save();
                }
                if(!String.Equals((string)shortcut.TargetPath,app,StringComparison.OrdinalIgnoreCase) ||
                   !String.IsNullOrEmpty((string)shortcut.Arguments))
                    throw new InvalidDataException(L.T("В автозагрузке уже есть другой ярлык PixelClick. Он сохранён.","A different PixelClick shortcut already exists in Startup. It was left unchanged."));
                return true;
            } finally {Marshal.FinalReleaseComObject(shortcut);}
        } finally {Marshal.FinalReleaseComObject(shell);}
    }
    public bool Enabled {get{return ReadOrCreate(false);}}
    public void Set(bool enable) {
        if(enable) {
            if(!File.Exists(app))throw new IOException(L.T("Сначала установите PixelClick через PixelClick-Setup.exe.","Install PixelClick with PixelClick-Setup.exe first."));
            if(!Enabled)ReadOrCreate(true);
        } else if(Enabled)File.Delete(link);
        if(Enabled!=enable)throw new IOException(L.T("Не удалось изменить ярлык автозагрузки.","Could not update the Startup shortcut."));
    }
    internal void RemoveOwnedLink(){
        if(link==null || !File.Exists(link))return;
        Payload.Check(link);
        try{Set(false);}catch(InvalidDataException){ /* unrelated shortcut */ }
    }
    public void Launch(){
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(app){
            WorkingDirectory=Path.GetDirectoryName(app),UseShellExecute=false});
    }
}
