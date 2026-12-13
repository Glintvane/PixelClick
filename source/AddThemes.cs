using System;
using System.IO; using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

static class AddThemes {
    static readonly string Title = L.T("Курсоры «Мини»","Mini cursor themes");
    const string Schemes = @"Control Panel\Cursors\Schemes";
    static readonly string[] Themes=Payload.Themes;
    static readonly string[] Names=Array.ConvertAll(Themes,theme=>L.SchemeName(theme,L.Russian));
    static readonly string[] Roles=Payload.Roles,Extra=Payload.Extra;

    static string Mapping(string dest,int i){return String.Join(",",Array.ConvertAll(Roles,f=>Path.Combine(dest,Themes[i],f)));}
    static void CheckNames(RegistryKey k,string dest) {
        if (k == null) return;
        foreach (string value in k.GetValueNames())
            for(int i=0;i<Names.Length;i++)
                if (String.Equals(Names[i], value, StringComparison.OrdinalIgnoreCase) && (!Directory.Exists(dest) || !String.Equals(k.GetValue(value) as string,Mapping(dest,i),StringComparison.OrdinalIgnoreCase)))
                    throw new IOException(L.T("Схема «","The scheme ") + Names[i] + L.T("» уже существует."," already exists."));
    }
    static bool IsRegularFile(string path) {
        return File.Exists(path)
            && (File.GetAttributes(Path.GetDirectoryName(path))&FileAttributes.ReparsePoint)==0
            && (File.GetAttributes(path)&FileAttributes.ReparsePoint)==0;
    }
    static bool SameBytes(string a,string b) {
        return new FileInfo(a).Length==new FileInfo(b).Length
            && File.ReadAllBytes(a).SequenceEqual(File.ReadAllBytes(b));
    }
    static IOException ExistingVersion(){
        return new IOException(L.T("В папке уже есть другая версия. Файлы сохранены.","A different version is already present. Existing files were left unchanged."));
    }
    static string Sha256(string path) {
        using(var sha=System.Security.Cryptography.SHA256.Create())
        using(var stream=File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
    }
    static bool IsOfficialRelease(string digest) {
        return digest=="BD90625E8AB15567EE502A53A2C7FD8F3C5F5A502F7DADB69F01B3A936ED322C" // v1.0.0
            || digest=="DDBFB88F42BB221486D724DA657C2FF389B476E21EC26974563ECDA8FE361114" // v1.0.1
            || digest=="527638FF41D3AAB02902AA8F558088EC29BE971FEF9A4A20EC7A3BAE43F8EFA5" // v1.1.0
            || digest=="FB44B96AD7906E98FD4F718F8CAE43BFA637996580A9061748AF53EDE3583316" // v1.1.1
            || digest=="293D3A860163C178D636D63A1F7A22D81DA95B618DA45958E57456F12C19030F"; // v1.2.0
    }
    internal static void UpdateInstalledApp(string app,string installed,string mutexName) {
        if(!IsRegularFile(installed))throw ExistingVersion();
        if(SameBytes(installed,app))return;
        if(!IsOfficialRelease(Sha256(installed)))throw ExistingVersion();
        bool idle;
        using(var guard=new System.Threading.Mutex(true,mutexName,out idle)){
            if(!idle)throw new IOException(L.T("Закройте PixelClick через значок в трее и запустите установку снова.","Exit PixelClick from the system tray and run the installer again."));
            string temp=Path.Combine(Path.GetDirectoryName(installed),Guid.NewGuid().ToString("N")+".tmp");
            File.Copy(app,temp,false);
            try {
                if(!IsRegularFile(installed) || !IsOfficialRelease(Sha256(installed)))
                    throw ExistingVersion();
                File.Replace(temp,installed,null);
            } finally { if(File.Exists(temp))File.Delete(temp); }
        }
    }

    internal static void Add(RegistryKey account,string local) {
        if (!Path.IsPathRooted(local) || local.Contains(",") || local.Contains("%"))
            throw new IOException(L.T("Windows не сможет прочитать путь к папке схем.","Windows cannot read the path to the cursor schemes."));
        string parent = Path.Combine(local, "PixelCursors");
        string dest = Path.Combine(parent, "Mini02");
        using(RegistryKey k=account.OpenSubKey(Schemes))CheckNames(k,dest);
        Directory.CreateDirectory(parent);
        if ((File.GetAttributes(parent) & FileAttributes.ReparsePoint) != 0)
            throw new IOException(L.T("Папка PixelCursors перенаправлена.","The PixelCursors folder has been redirected."));
        if (Directory.Exists(dest)) {
            if ((File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)
                throw new IOException(L.T("Папка схем перенаправлена.","The cursor scheme folder has been redirected."));
            string installed=Path.Combine(dest,"PixelClick.exe");
            foreach(var theme in Themes){
                string dir=Path.Combine(dest,theme);
                if(Directory.Exists(dir))Payload.Check(dir);
                foreach(var file in Roles.Concat(Extra)){
                    string path=Path.Combine(dir,file);
                    if(Directory.Exists(path))throw ExistingVersion();
                    if(File.Exists(path) && (!IsRegularFile(path) || Sha256(path)!=Payload.Hash(Payload.Resource(theme+"."+file))))throw ExistingVersion();
                }
            }
            if(File.Exists(installed)){
                string app=Path.Combine(parent,Guid.NewGuid().ToString("N")+".tmp");
                Payload.Copy("Application",app);
                try{UpdateInstalledApp(app,installed,L.AppMutex);}
                finally{File.Delete(app);}
            }else Payload.Copy("Application",installed);
            foreach(var theme in Themes){
                string dir=Path.Combine(dest,theme);
                Directory.CreateDirectory(dir);
                Payload.Check(dir);
                foreach(var file in Roles.Concat(Extra)){
                    string path=Path.Combine(dir,file);
                    if(!File.Exists(path))Payload.Copy(theme+"."+file,path);
                }
            }
        } else {
            if(File.Exists(dest))throw ExistingVersion();
            string stage=Path.Combine(parent,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(stage);
            Payload.Copy("Application",Path.Combine(stage,"PixelClick.exe"));
            foreach(string theme in Themes){
                Directory.CreateDirectory(Path.Combine(stage,theme));
                foreach(string file in Roles.Concat(Extra))
                    Payload.Copy(theme+"."+file,Path.Combine(stage,theme,file));
            }
            // Windows can briefly hold a new executable open during scanning.
            for(int attempt=0;;attempt++){
                try{Directory.Move(stage,dest);break;}
                catch(IOException){
                    if(attempt>=8||Directory.Exists(dest)||File.Exists(dest))throw;
                    System.Threading.Thread.Sleep(125*(attempt+1));
                }
            }
        }
        using (RegistryKey k = account.CreateSubKey(Schemes)) {
            CheckNames(k,dest);
            for (int i=0; i<Themes.Length; i++) {
                string dir = Path.Combine(dest,Themes[i]);
                string paths = String.Join(",", Array.ConvertAll(Roles, f => Path.Combine(dir,f)));
                if (Array.Exists(k.GetValueNames(), n => String.Equals(n, Names[i], StringComparison.OrdinalIgnoreCase)))
                    {
                    if(String.Equals(k.GetValue(Names[i]) as string,paths,StringComparison.OrdinalIgnoreCase))continue;
                    throw new IOException(L.T("Схема уже существует. ","The scheme already exists: ") + Names[i]);
                }
                k.SetValue(Names[i],paths,RegistryValueKind.String);
            }
        }
    }

    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        try{
            var app=new Startup();
            var schemes=new SchemeSwitch();
            bool update=File.Exists(app.ProgramPath);
            using(var form=new Picker(update,schemes.Current())){
                if(form.ShowDialog()!=DialogResult.OK)return;
                using(var guard=SetupGuard.Acquire()){
                    Add(Registry.CurrentUser,Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
                    schemes.Capture();
                    schemes.Change(form.Choice);
                    if(form.AtLogin)try{app.Set(true);}catch(Exception ex){MessageBox.Show(ex.Message,Title);}
                }
                if(form.Launch)app.Launch();
                if(!form.Launch)MessageBox.Show(L.T("Тема применена. Чтобы включить анимацию, запустите файл: ","Theme applied. To enable animations, launch: ")+app.ProgramPath,Title);
                else MessageBox.Show(L.T("Готово! Чтобы вернуть прежние курсоры, дважды щёлкните по варежке возле часов.","Done! Double-click the tray mitten to restore your previous pointers."),Title);
            }
        }catch(Exception ex){MessageBox.Show(ex.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    }
}
