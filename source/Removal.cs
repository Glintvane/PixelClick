using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class Removal {
    internal static bool Confirm(){
        if(MessageBox.Show(L.T("Удалить PixelClick для вашей учётной записи?\nЕсли вы хотите только вернуть курсоры, отмените удаление и дважды щёлкните по варежке.",
            "Uninstall PixelClick for your account?\nTo restore your pointers instead, cancel and double-click the mitten."),"PixelClick",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return false;
        return MessageBox.Show(L.T("Вернуть прежние указатели, если включена «Мини», и удалить все три темы, программу и её автозапуск?\nДля возврата понадобится установщик.",
            "Restore your previous pointers if Mini is active and remove all three themes, the app and its startup shortcut?\nYou will need the installer to reinstall."),"PixelClick",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
    }
    static bool Uses(string path,string folder){
        if(String.IsNullOrWhiteSpace(path))return false;
        string expanded=Environment.ExpandEnvironmentVariables(path);
        return Path.GetFullPath(expanded).StartsWith(folder+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    }
    internal static void RemoveData(Startup startup,SchemeSwitch sw,RegistryKey user){
        string app=startup.ProgramPath;
        string folder=Path.GetDirectoryName(app);
        Payload.Check(Path.GetDirectoryName(folder));
        Payload.Check(folder);
        Payload.Check(app);
        foreach(var t in Payload.Themes){
            var dir=Path.Combine(folder,t);
            if(!Directory.Exists(dir))continue;
            Payload.Check(dir);
            foreach(string name in Payload.Roles.Concat(Payload.Extra)){
                string path=Path.Combine(dir,name);
                if(!File.Exists(path))continue;
                Payload.Check(path);
                if(Payload.Hash(File.OpenRead(path))!=Payload.Hash(Payload.Resource(t+"."+name)))
                    throw new IOException(L.T("Изменённый файл сохранён. Удаление отменено. ","Modified file preserved. Uninstall cancelled. ")+path);
            }
        }
        var owned=new System.Collections.Generic.Dictionary<string,string>();
        using(var registered=user.OpenSubKey(SchemeSwitch.ActiveKey+@"\Schemes",true)){
            if(registered!=null)foreach(string name in registered.GetValueNames()){
                string value=registered.GetValue(name) as string;
                if(value==null)continue;
                string expanded=Environment.ExpandEnvironmentVariables(value);
                if(Payload.Themes.Any(t=>L.MatchesScheme(name,t)&&String.Equals(expanded,Payload.Mapping(folder,t),StringComparison.OrdinalIgnoreCase)))
                    owned.Add(name,value);
                else if(expanded.Split(',').Any(p=>Uses(p,folder)))
                    throw new IOException(L.T("Другая схема использует эти файлы: ","Another scheme uses these files: ")+name);
            }
            if(sw.Current()!=null)sw.Change(null);
            using(var active=user.OpenSubKey(SchemeSwitch.ActiveKey)){
                foreach(var name in Payload.Roles)
                    if(Uses(active.GetValue(Path.GetFileNameWithoutExtension(name)) as string,folder))
                        throw new IOException(L.T("Сначала выберите другую схему через «Настроить указатели».","Choose a non-Mini scheme in Pointer settings first."));
            }
            startup.RemoveOwnedLink();
            foreach(var pair in owned)
                if(Equals(registered.GetValue(pair.Key),pair.Value))registered.DeleteValue(pair.Key,false);
        }
        using(var saved=user.OpenSubKey(SchemeSwitch.StoreKey,true)){
            if(saved!=null){
                saved.DeleteValue("Previous",false);
                saved.DeleteValue("LastMini",false);
            }
        }
        foreach(string t in Payload.Themes){
            string dir=Path.Combine(folder,t);
            if(!Directory.Exists(dir))continue;
            Payload.Check(dir);
            foreach(string name in Payload.Roles.Concat(Payload.Extra)){
                string file=Path.Combine(dir,name);
                if(!File.Exists(file))continue;
                Payload.Check(file);
                if(Payload.Hash(File.OpenRead(file))==Payload.Hash(Payload.Resource(t+"."+name)))File.Delete(file);
            }
            if(!Directory.EnumerateFileSystemEntries(dir).Any())Directory.Delete(dir,false);
        }
    }
    internal static void Run(Startup startup,SchemeSwitch sw,RegistryKey user){
        if(!String.Equals(Application.ExecutablePath,startup.ProgramPath,StringComparison.OrdinalIgnoreCase))
            throw new IOException(L.T("Запустите установленную копию из папки Mini02.","Run the installed copy from Mini02."));
        string hash=Payload.Hash(File.OpenRead(startup.ProgramPath));
        RemoveData(startup,sw,user);
        // Wait for this process to release its own image. No user paths in the command.
        Finish(CleanupCommand(Process.GetCurrentProcess().Id,hash),startup);
    }
    internal static string CleanupCommand(int pid,string hash){
        if(pid<1 || !System.Text.RegularExpressions.Regex.IsMatch(hash,@"\A[A-F0-9]{64}\z"))throw new InvalidDataException();
        return @"$ErrorActionPreference='Stop'; $p=Get-Process -Id "+pid+@" -ErrorAction SilentlyContinue; if($p -and !$p.WaitForExit(15000)){exit}; $a=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'PixelCursors'; $b=Join-Path $a 'Mini02'; $f=Join-Path $b 'PixelClick.exe'; foreach($i in $a,$b,$f){if((Get-Item -LiteralPath $i).Attributes -band [IO.FileAttributes]::ReparsePoint){exit}}; if((Get-FileHash -LiteralPath $f).Hash -eq '"+hash+@"'){[IO.File]::Delete($f); if(![IO.Directory]::GetFileSystemEntries($b).Length){[IO.Directory]::Delete($b,$false)}}";
    }
    static void Finish(string command,Startup startup){
        var info=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe"),"-NoProfile -NonInteractive -Command \""+command+"\""){
            WorkingDirectory=Environment.SystemDirectory,UseShellExecute=false,CreateNoWindow=true};
        try{using(Process child=Process.Start(info)){}}
        catch{MessageBox.Show(L.T("После выхода удалите файл вручную:\n","After exit, remove this file manually:\n")+startup.ProgramPath);}
    }
}
