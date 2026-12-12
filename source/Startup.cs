using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class Startup {
    readonly string link, app;
    public Startup():this(Environment.GetFolderPath(Environment.SpecialFolder.Startup),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelCursors","Mini02","PixelClick.exe")) {}
    internal Startup(string folder,string exe) {
        if(!Path.IsPathRooted(exe))throw new IOException("Недоступен профиль Windows.");
        link=Path.IsPathRooted(folder)?Path.Combine(folder,"PixelClick.lnk"):null;
        app=exe;
    }
    public string ProgramPath {get{return app;}}
    bool ReadOrCreate(bool create) {
        if(link==null)throw new IOException("Недоступна папка автозагрузки.");
        if(!create && !File.Exists(link))return false;
        if(create && File.Exists(link))throw new IOException("Имя ярлыка уже занято.");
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
                    throw new IOException("В автозагрузке уже есть другой ярлык PixelClick. Он сохранён.");
                return true;
            } finally {Marshal.FinalReleaseComObject(shortcut);}
        } finally {Marshal.FinalReleaseComObject(shell);}
    }
    public bool Enabled {get{return ReadOrCreate(false);}}
    public void Set(bool enable) {
        if(enable) {
            if(!File.Exists(app))throw new IOException("Сначала установите PixelClick через AddThemes.exe.");
            if(!Enabled)ReadOrCreate(true);
        } else if(Enabled)File.Delete(link);
        if(Enabled!=enable)throw new IOException("Не удалось изменить ярлык автозагрузки.");
    }
    public void Launch(){
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(app){
            WorkingDirectory=Path.GetDirectoryName(app),UseShellExecute=false});
    }
}
