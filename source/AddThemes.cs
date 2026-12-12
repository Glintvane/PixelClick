using System;
using System.IO; using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

static class AddThemes {
    const string Title = "Курсоры «Мини»";
    const string Schemes = @"Control Panel\Cursors\Schemes";
    static readonly string[] Themes = {"Lights", "Retro", "Frost"};
    static readonly string[] Names = {"Мини · Гирлянда", "Мини · Ретро", "Мини · Иней"};
    static readonly string[] Roles = "Arrow.ani Help.cur AppStarting.ani Wait.ani Crosshair.cur IBeam.cur NWPen.cur No.cur SizeNS.cur SizeWE.cur SizeNWSE.cur SizeNESW.cur SizeAll.cur UpArrow.cur Hand.cur Pin.cur Person.cur".Split();
    static readonly string[] Extra = "ArrowDown.cur HandDown.cur ArrowGrab.cur HandGrab.cur ArrowUp.ani HandUp.ani".Split();

    static string Mapping(string dest,int i){return String.Join(",",Array.ConvertAll(Roles,f=>Path.Combine(dest,Themes[i],f)));}
    static void CheckNames(RegistryKey k,string dest) {
        if (k == null) return;
        foreach (string value in k.GetValueNames())
            for(int i=0;i<Names.Length;i++)
                if (String.Equals(Names[i], value, StringComparison.OrdinalIgnoreCase) && (!Directory.Exists(dest) || !String.Equals(k.GetValue(value) as string,Mapping(dest,i),StringComparison.OrdinalIgnoreCase)))
                    throw new IOException("Схема «" + Names[i] + "» уже существует.");
    }
    static void Add() {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!Path.IsPathRooted(local) || local.Contains(",") || local.Contains("%"))
            throw new IOException("Windows не сможет прочитать путь к папке схем.");
        string parent = Path.Combine(local, "PixelCursors");
        string dest = Path.Combine(parent, "Mini02");
        string src = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mini");
        string app=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PixelClick.exe");
        if(!File.Exists(app))throw new IOException("Распакуйте архив целиком. Не найден PixelClick.exe.");
        using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Schemes)) CheckNames(k,dest);
        foreach (string theme in Themes)
            foreach (string file in Roles.Concat(Extra))
                if (!File.Exists(Path.Combine(src,theme,file)))
                    throw new IOException("Распакуйте архив целиком. Не найден файл " + theme + "\\" + file);
        Directory.CreateDirectory(parent);
        if ((File.GetAttributes(parent) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Папка PixelCursors перенаправлена.");
        if (Directory.Exists(dest)) {
            if ((File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)
                throw new IOException("Папка схем перенаправлена.");
            foreach(string rel in Themes.SelectMany(t=>Roles.Concat(Extra).Select(f=>Path.Combine(t,f))).Concat(new[]{"PixelClick.exe"})) {
                string a=Path.Combine(dest,rel);
                string b=rel=="PixelClick.exe"?app:Path.Combine(src,rel);
                if(!File.Exists(a) || (File.GetAttributes(Path.GetDirectoryName(a))&FileAttributes.ReparsePoint)!=0 || (File.GetAttributes(a)&FileAttributes.ReparsePoint)!=0 || new FileInfo(a).Length!=new FileInfo(b).Length || !File.ReadAllBytes(a).SequenceEqual(File.ReadAllBytes(b)))
                    throw new IOException("В папке уже есть другая версия. Файлы сохранены.");
            }
        } else {
        if (File.Exists(dest))
            throw new IOException("Папка уже существует.\n" + dest);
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
                    throw new IOException("Схема уже существует. " + Names[i]);
                }
                k.SetValue(Names[i],paths,RegistryValueKind.String);
            }
        }
    }

    [STAThread] static void Main() {
        var launch=new CheckBox { Text="Запустить PixelClick сейчас",Checked=true,AutoSize=true };
        var auto=new CheckBox { Text="Запускать при входе в Windows",Checked=true,AutoSize=true };
        bool startNow,atLogin;
        using(var form=new Form { Text="PixelClick",AutoScaleMode=AutoScaleMode.Dpi,AutoSize=true,
              AutoSizeMode=AutoSizeMode.GrowAndShrink,FormBorderStyle=FormBorderStyle.FixedDialog,
              StartPosition=FormStartPosition.CenterScreen,MaximizeBox=false,MinimizeBox=false,
              Font=System.Drawing.SystemFonts.MessageBoxFont }){
            var box=new FlowLayoutPanel {AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(17)};
            box.Controls.Add(new Label {AutoSize=true,Text="Установить три темы и PixelClick для вашей учётной записи?\nТекущая схема указателей сохранится.",Margin=new Padding(3,3,3,14)});
            box.Controls.Add(launch);box.Controls.Add(auto);
            var actions=new FlowLayoutPanel {AutoSize=true,WrapContents=false,Margin=new Padding(0,12,0,0)};
            var yes=new Button {Text="Установить",AutoSize=true,DialogResult=DialogResult.OK};
            var no=new Button {Text="Отмена",AutoSize=true,DialogResult=DialogResult.Cancel};
            actions.Controls.Add(yes);actions.Controls.Add(no);box.Controls.Add(actions);
            form.Controls.Add(box);form.CancelButton=no;form.AcceptButton=yes;
            if(form.ShowDialog()!=DialogResult.OK)return;
            startNow=launch.Checked;atLogin=auto.Checked;
        }
        try {
            Add();
            var app=new Startup();
            if(atLogin)try{app.Set(true);}catch(Exception e){MessageBox.Show("Не удалось включить автозапуск. "+e.Message,Title);}
            if(startNow)try{app.Launch();}catch(Exception e){MessageBox.Show("Не удалось запустить PixelClick. "+e.Message,Title);}
            MessageBox.Show("Схемы добавлены. Нажмите Win + R и введите main.cpl.\nНа вкладке «Указатели» выберите схему «Мини» и нажмите «Применить».",Title);
        } catch (Exception ex) {
            MessageBox.Show("Установка остановлена.\n" + ex.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}

