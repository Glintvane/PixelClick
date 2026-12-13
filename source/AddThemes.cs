using System;
using System.IO; using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

static class AddThemes {
    static readonly string Title = L.T("Курсоры «Мини»","Mini cursor themes");
    const string Schemes = @"Control Panel\Cursors\Schemes";
    static readonly string[] Themes = {"Lights", "Retro", "Frost"};
    static readonly string[] Names = Array.ConvertAll(Themes, theme => L.SchemeName(theme,L.Russian));
    static readonly string[] Roles = "Arrow.ani Help.cur AppStarting.ani Wait.ani Crosshair.cur IBeam.cur NWPen.cur No.cur SizeNS.cur SizeWE.cur SizeNWSE.cur SizeNESW.cur SizeAll.cur UpArrow.cur Hand.cur Pin.cur Person.cur".Split();
    static readonly string[] Extra = "ArrowDown.cur HandDown.cur ArrowGrab.cur HandGrab.cur ArrowUp.ani HandUp.ani".Split();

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
            || digest=="FB44B96AD7906E98FD4F718F8CAE43BFA637996580A9061748AF53EDE3583316"; // v1.1.1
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

    static void Add() {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!Path.IsPathRooted(local) || local.Contains(",") || local.Contains("%"))
            throw new IOException(L.T("Windows не сможет прочитать путь к папке схем.","Windows cannot read the path to the cursor schemes."));
        string parent = Path.Combine(local, "PixelCursors");
        string dest = Path.Combine(parent, "Mini02");
        string src = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mini");
        string app=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PixelClick.exe");
        if(!File.Exists(app))throw new IOException(L.T("Распакуйте архив целиком. Не найден PixelClick.exe.","Extract the entire archive. PixelClick.exe was not found."));
        using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Schemes)) CheckNames(k,dest);
        foreach (string theme in Themes)
            foreach (string file in Roles.Concat(Extra))
                if (!File.Exists(Path.Combine(src,theme,file)))
                    throw new IOException(L.T("Распакуйте архив целиком. Не найден файл ","Extract the entire archive. Missing file: ") + theme + "\\" + file);
        Directory.CreateDirectory(parent);
        if ((File.GetAttributes(parent) & FileAttributes.ReparsePoint) != 0)
            throw new IOException(L.T("Папка PixelCursors перенаправлена.","The PixelCursors folder has been redirected."));
        if (Directory.Exists(dest)) {
            if ((File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)
                throw new IOException(L.T("Папка схем перенаправлена.","The cursor scheme folder has been redirected."));
            foreach(string rel in Themes.SelectMany(t=>Roles.Concat(Extra).Select(f=>Path.Combine(t,f)))) {
                string a=Path.Combine(dest,rel);
                string b=Path.Combine(src,rel);
                if(!IsRegularFile(a) || !SameBytes(a,b))
                    throw ExistingVersion();
            }
            UpdateInstalledApp(app,Path.Combine(dest,"PixelClick.exe"),L.AppMutex);
        } else {
        if (File.Exists(dest))
            throw new IOException(L.T("Папка уже существует.\n","The folder already exists.\n") + dest);
        string stage = Path.Combine(parent, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        File.Copy(app,Path.Combine(stage,"PixelClick.exe"),false);
        foreach (string theme in Themes) {
            Directory.CreateDirectory(Path.Combine(stage,theme));
            foreach (string file in Roles.Concat(Extra))
                File.Copy(Path.Combine(src,theme,file), Path.Combine(stage,theme,file), false);
        }
        // Directory.Move fails if the destination appeared during staging.
        Directory.Move(stage,dest);
        }
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Schemes)) {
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

    [STAThread] static void Main() {
        var launch=new CheckBox { Text=L.T("Запустить PixelClick сейчас","Start PixelClick now"),Checked=true,AutoSize=true };
        var auto=new CheckBox { Text=L.T("Запускать при входе в Windows","Start when I sign in to Windows"),Checked=true,AutoSize=true };
        bool updating=File.Exists(new Startup().ProgramPath);
        var pointers=new CheckBox { Text=L.T("Открыть свойства мыши после установки","Open Mouse Properties after installation"),AutoSize=true };
        bool startNow,atLogin,openPointers;
        using(var form=new Form { Text="PixelClick",AutoScaleMode=AutoScaleMode.Dpi,AutoSize=true,
              AutoSizeMode=AutoSizeMode.GrowAndShrink,FormBorderStyle=FormBorderStyle.FixedDialog,
              StartPosition=FormStartPosition.CenterScreen,MaximizeBox=false,MinimizeBox=false,
              Font=System.Drawing.SystemFonts.MessageBoxFont }){
            var box=new FlowLayoutPanel {AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(17)};
            box.Controls.Add(new Label {AutoSize=true,Text=L.T("Установить три темы и PixelClick для вашей учётной записи?\nТекущая схема указателей сохранится.","Install three cursor themes and PixelClick for your account?\nYour current pointer scheme will stay selected."),Margin=new Padding(3,3,3,14)});
            box.Controls.Add(launch);
            if(updating)
                box.Controls.Add(new Label {AutoSize=true,Text=L.T("Настройки автозапуска сохранятся.","Your startup preference will stay the same.")});
            else box.Controls.Add(auto);
            box.Controls.Add(pointers);
            var actions=new FlowLayoutPanel {AutoSize=true,WrapContents=false,Margin=new Padding(0,12,0,0)};
            var yes=new Button {Text=L.T("Установить","Install"),AutoSize=true,DialogResult=DialogResult.OK};
            var no=new Button {Text=L.T("Отмена","Cancel"),AutoSize=true,DialogResult=DialogResult.Cancel};
            actions.Controls.Add(yes);actions.Controls.Add(no);box.Controls.Add(actions);
            form.Controls.Add(box);form.CancelButton=no;form.AcceptButton=yes;
            if(form.ShowDialog()!=DialogResult.OK)return;
            startNow=launch.Checked;atLogin=!updating && auto.Checked;openPointers=pointers.Checked;
        }
        try {
            Add();
            new SchemeSwitch().Capture();
            var app=new Startup();
            if(atLogin)try{app.Set(true);}catch(Exception e){MessageBox.Show(L.T("Не удалось включить автозапуск. ","Could not enable startup. ")+e.Message,Title);}
            if(startNow)try{app.Launch();}catch(Exception e){MessageBox.Show(L.T("Не удалось запустить PixelClick. ","Could not start PixelClick. ")+e.Message,Title);}
            if(openPointers)PointerSettings.Open();
            else MessageBox.Show(L.T("Схемы добавлены. Дважды щёлкните по варежке в трее, чтобы включить или вернуть курсоры.\nПравая кнопка → Темы. Если запуск отключён, откройте PixelClick.exe.","Double-click the tray mitten to switch pointers or restore them.\nRight-click for Themes. Launch PixelClick.exe if needed."),Title);
        } catch (Exception ex) {
            MessageBox.Show(L.T("Установка остановлена.\n","Installation stopped.\n") + ex.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}

