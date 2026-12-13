using System;
using System.IO;
using Microsoft.Win32;
using System.Runtime.InteropServices;

// Only pointer roles and the scheme identity are changed. Keep speed, size,
// accessibility and the list of registered Windows schemes intact.
internal sealed class SchemeSwitch {
    internal const string ActiveKey=@"Control Panel\Cursors";
    internal const string StoreKey=@"Software\PixelClick\Switch";
    internal static readonly string[] Themes={"Retro","Lights","Frost"};
    static readonly string[] Roles="Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person".Split();
    readonly RegistryKey root;
    readonly string folder;
    readonly Action reload;
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern bool SystemParametersInfo(int action,int p,IntPtr data,int flags);
    static void Reload(){
        if(!SystemParametersInfo(0x57,0,IntPtr.Zero,0))
            throw new IOException(L.T("Windows не применила указатели.","Windows could not apply the pointers."));
    }
    public SchemeSwitch():this(Registry.CurrentUser,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PixelCursors","Mini02"),Reload){}
    internal SchemeSwitch(RegistryKey key,string path,Action apply){
        root=key; folder=path; reload=apply;
    }
    static string Name(int i){
        return i<Roles.Length ? Roles[i] : i==Roles.Length ? "" : "Scheme Source";
    }
    static readonly int Count=Roles.Length+2;
    sealed class Scheme {
        internal readonly object[] values=new object[Count];
        internal readonly RegistryValueKind[] kinds=new RegistryValueKind[Count];
        internal void Validate(){
            for(int i=0;i<Count;i++){
                if(values[i]==null)continue;
                if(i==Count-1 ? kinds[i]!=RegistryValueKind.DWord :
                    (kinds[i]!=RegistryValueKind.String && kinds[i]!=RegistryValueKind.ExpandString))
                    throw new InvalidDataException();
            }
        }
        internal byte[] Pack(){
            using(var buf=new MemoryStream())
            using(var writer=new BinaryWriter(buf)){
                writer.Write(1);
                for(int i=0;i<Count;i++){
                    writer.Write((int)kinds[i]);
                    if(values[i]==null)continue;
                    if(i==Count-1)writer.Write((int)values[i]);
                    else writer.Write((string)values[i]);
                }
                if(buf.Length>131072)throw new InvalidDataException();
                return buf.ToArray();
            }
        }
        internal static Scheme Unpack(byte[] bytes){
            if(bytes==null || bytes.Length>131072)throw new InvalidDataException();
            var s=new Scheme();
            using(var stream=new MemoryStream(bytes))
            using(var reader=new BinaryReader(stream)){
                if(reader.ReadInt32()!=1)throw new InvalidDataException();
                for(int i=0;i<Count;i++){
                    s.kinds[i]=(RegistryValueKind)reader.ReadInt32();
                    if(s.kinds[i]==RegistryValueKind.Unknown)continue;
                    s.values[i]= i==Count-1 ? (object)reader.ReadInt32() : reader.ReadString();
                }
                if(stream.Position!=stream.Length)throw new InvalidDataException();
            }
            s.Validate();
            return s;
        }
        internal void Write(RegistryKey k){
            for(int i=0;i<Count;i++){
                if(values[i]==null)k.DeleteValue(Name(i),false);
                else k.SetValue(Name(i),values[i],kinds[i]);
            }
        }
        internal void CheckFiles(){
            for(int i=0;i<Roles.Length;i++){
                var raw=values[i] as string;
                if(String.IsNullOrEmpty(raw))continue;
                string path=Environment.ExpandEnvironmentVariables(raw);
                if(!File.Exists(path))throw new IOException(L.T("Не найден файл указателя: ","Missing cursor file: ")+path);
            }
        }
    }
    static Scheme Read(RegistryKey key){
        var s=new Scheme();
        for(int i=0;i<Count;i++){
            s.values[i]=key.GetValue(Name(i),null,RegistryValueOptions.DoNotExpandEnvironmentNames);
            if(s.values[i]!=null)s.kinds[i]=key.GetValueKind(Name(i));
        }
        s.Validate();
        return s;
    }
    string Theme(Scheme s){
        string path=Environment.ExpandEnvironmentVariables(s.values[0] as string ?? "");
        foreach(string t in Themes)
            if(String.Equals(path,Path.Combine(folder,t,"Arrow.ani"),StringComparison.OrdinalIgnoreCase)){
                var candidate=Mini(t);
                for(int i=1;i<Roles.Length;i++){
                    var actual=Environment.ExpandEnvironmentVariables(s.values[i] as string ?? "");
                    if(!String.Equals(actual,(string)candidate.values[i],StringComparison.OrdinalIgnoreCase))return null;
                }
                return t;
            }
        return null;
    }
    internal string Current(){
        using(var active=root.OpenSubKey(ActiveKey))return Theme(Read(active));
    }
    Scheme Mini(string theme){
        if(Array.IndexOf(Themes,theme)<0)throw new InvalidDataException();
        var s=new Scheme();
        for(int i=0;i<Roles.Length;i++){
            string ext=(i==0 || i==2 || i==3)?".ani":".cur";
            s.values[i]=Path.Combine(folder,theme,Roles[i]+ext);
            s.kinds[i]=RegistryValueKind.ExpandString;
        }
        s.values[Count-2]=L.SchemeName(theme,L.Russian);
        s.kinds[Count-2]=RegistryValueKind.String;
        s.values[Count-1]=1;
        s.kinds[Count-1]=RegistryValueKind.DWord;
        return s;
    }
    public void Capture(){
        using(var active=root.OpenSubKey(ActiveKey))
        using(var store=root.CreateSubKey(StoreKey)){
            var s=Read(active);
            var theme=Theme(s);
            if(theme==null)store.SetValue("Previous",s.Pack(),RegistryValueKind.Binary);
            else store.SetValue("LastMini",theme);
        }
    }
    // null toggles. A named theme is an explicit selection.
    public bool Change(string selected){
        using(var active=root.OpenSubKey(ActiveKey,true))
        using(var store=root.CreateSubKey(StoreKey)){
            var previous=Read(active);
            string current=Theme(previous);
            bool enable=selected!=null || current==null;
            Scheme next;
            if(enable){
                selected=selected ?? (store.GetValue("LastMini") as string) ?? "Retro";
                next=Mini(selected);
            }else{
                var backup=store.GetValue("Previous") as byte[];
                if(backup==null){
                    store.SetValue("LastMini",current);
                    throw new InvalidOperationException(L.T("Выберите прежнюю схему в окне «Указатели» и нажмите «Применить». Затем дважды щёлкните по варежке. PixelClick запомнит обе схемы.",
                     "Select your previous scheme in Mouse Properties and click Apply. Then double-click the mitten to remember both schemes."));
                }
                next=Scheme.Unpack(backup);
                if(Theme(next)!=null)throw new InvalidDataException();
            }
            if(current==null)previous.CheckFiles();
            next.CheckFiles();
            if(current==null)store.SetValue("Previous",previous.Pack(),RegistryValueKind.Binary);
            store.SetValue("LastMini",enable?selected:current);
            try{next.Write(active);reload();}
            catch{previous.Write(active);reload();throw;}
            return enable;
        }
    }
}
