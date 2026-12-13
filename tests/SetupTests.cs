using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using Microsoft.Win32;

static class SetupTests {
 [STAThread] static void Main(){
    Application.EnableVisualStyles();
    string id=@"Software\PixelClickTest_"+Guid.NewGuid().ToString("N");
    string local=Directory.CreateDirectory(Path.GetFullPath(Guid.NewGuid().ToString("N"))).FullName;
    string folder=Path.Combine(local,"PixelCursors","Mini02");
    var app=new Startup(local,Path.Combine(folder,"PixelClick.exe"));
    using(var p=new Picker(false,null)){
        p.StartPosition=FormStartPosition.Manual;p.Location=new Point(-16000,-16000);p.ShowInTaskbar=false;p.Show();p.PerformLayout();Application.DoEvents();
        var h=p.Handle;
        using(var b=new Bitmap(p.Width,p.Height)){
            p.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));
            b.Save("setup.png");
        }
        if(p.Choice!="Retro" || !p.Launch || !p.AtLogin)throw new Exception("defaults");
    }
    using(var user=Registry.CurrentUser.CreateSubKey(id)){
      try{
        using(var k=user.CreateSubKey(SchemeSwitch.ActiveKey)){
            k.SetValue("","Family");
            k.SetValue("Arrow","");
        }
        var sw=new SchemeSwitch(user,folder,delegate{});
        AddThemes.Add(user,local);
        sw.Capture();sw.Change("Lights");
        app.Set(true);
        var extra=Path.Combine(folder,"Frost","keep.txt");
        File.WriteAllText(extra,"keep");
        if(!app.Enabled || sw.Current()!="Lights" || Directory.GetFiles(folder,"*",SearchOption.AllDirectories).Length!=71)throw new Exception();
        Removal.RemoveData(app,sw,user);
        if(app.Enabled || sw.Current()!=null || File.ReadAllText(extra)!="keep")throw new Exception("cleanup");
        using(var k=user.OpenSubKey(SchemeSwitch.ActiveKey)){
            if((string)k.GetValue("")!="Family" || k.OpenSubKey("Schemes").ValueCount!=0)throw new Exception("restore");
        }
        File.Delete(app.ProgramPath);
        AddThemes.Add(user,local);
        var other=new Startup(local,extra);
        other.Set(true);
        sw.Capture();sw.Change("Frost");
        string file=Path.Combine(folder,"Retro","Hand.cur");
        File.WriteAllText(file,"changed");
        bool blocked=false;
        try{Removal.RemoveData(app,sw,user);}catch(IOException){blocked=true;}
        if(!blocked || !File.Exists(file) || !other.Enabled)throw new Exception("tamper");
        File.Delete(file); Payload.Copy("Retro.Hand.cur",file);
        Removal.RemoveData(app,sw,user);
        if(!other.Enabled || !File.Exists(extra) || sw.Current()!=null)throw new Exception("foreign shortcut");
        string cmd=Removal.CleanupCommand(System.Diagnostics.Process.GetCurrentProcess().Id,Payload.Hash(File.OpenRead(app.ProgramPath)));
        string prefix="([Environment]::GetFolderPath('LocalApplicationData'))";
        if(!cmd.Contains(prefix))throw new Exception("Test root");
        File.WriteAllText("cleanup-test.ps1",cmd.Replace(prefix,"'"+local.Replace("'","''")+"'"),System.Text.Encoding.UTF8);
        File.WriteAllText("fixture.txt",local);
        Console.WriteLine("Install, UI defaults, restore, uninstall, leftover folder reinstall, modified file and unrelated shortcut passed.");
      }finally{Registry.CurrentUser.DeleteSubKeyTree(id);}
    }
 }
}

