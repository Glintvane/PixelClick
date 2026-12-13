using System;
using System.IO;
using Microsoft.Win32;

static class SwitchTests {
    static int checks;
    static void Check(bool ok){if(!ok)throw new Exception("Test failed "+checks); checks++;}
    static void Main(){
        string id=@"Software\PixelClickTest_"+Guid.NewGuid().ToString("N");
        string folder=Path.GetFullPath("Mini");
        using(var root=Registry.CurrentUser.CreateSubKey(id)){
            try{
                int refreshes=0;
                var sw=new SchemeSwitch(root,folder,delegate{refreshes++;});
                using(var k=root.CreateSubKey(SchemeSwitch.ActiveKey)){
                    k.SetValue("","Family");
                    k.SetValue("CursorBaseSize",48);
                    k.SetValue("Arrow",@"%SystemRoot%\Cursors\aero_arrow.cur",RegistryValueKind.ExpandString);
                    k.SetValue("Crosshair","");
                    sw.Capture();
                    Check(sw.Current()==null&&refreshes==0);
                    Check(sw.Change(null)&&sw.Current()=="Retro");
                    Check(sw.Change("Lights")&&sw.Current()=="Lights");
                    sw=new SchemeSwitch(root,folder,delegate{refreshes++;});
                    Check(!sw.Change(null));
                    Check((string)k.GetValue("")=="Family");
                    Check(k.GetValue("Hand")==null&&k.GetValue("Scheme Source")==null);
                    Check(k.GetValueKind("Arrow")==RegistryValueKind.ExpandString);
                    Check((string)k.GetValue("Arrow",null,RegistryValueOptions.DoNotExpandEnvironmentNames)==@"%SystemRoot%\Cursors\aero_arrow.cur");
                    Check((string)k.GetValue("Crosshair")=="");
                    Check((int)k.GetValue("CursorBaseSize")==48);
                    k.SetValue("","Family2");
                    Check(sw.Change(null)&&sw.Current()=="Lights");
                    Check(sw.Change("Frost"));
                    Check(!sw.Change(null)&&(string)k.GetValue("")=="Family2");
                    bool failed=false;
                    var broken=new SchemeSwitch(root,folder,delegate{if(!failed){failed=true;throw new IOException();}});
                    try{broken.Change(null);}catch(IOException){}
                    Check(failed&&sw.Current()==null&&(string)k.GetValue("")=="Family2");
                    Check(sw.Change(null)&&sw.Current()=="Frost");
                    using(var s=root.OpenSubKey(SchemeSwitch.StoreKey,true))s.DeleteValue("Previous");
                    bool asked=false;
                    try{sw.Change(null);}catch(InvalidOperationException){asked=true;}
                    Check(asked&&sw.Current()=="Frost");
                    k.SetValue("Arrow",""); k.SetValue("","Family3");
                    Check(sw.Change(null)&&sw.Current()=="Frost");
                    Check(!sw.Change(null)&&(string)k.GetValue("")=="Family3");
                    Check(k.GetValue("Arrow") as string=="");
                    k.SetValue("Arrow",Path.Combine(folder,"Frost","Arrow.ani"));
                    k.SetValue("Hand",Path.Combine(folder,"Retro","Hand.cur"));
                    Check(sw.Current()==null);
                    Check(sw.Change("Lights"));
                    Check(!sw.Change(null));
                    Check((string)k.GetValue("Hand")==Path.Combine(folder,"Retro","Hand.cur"));
                    k.SetValue("Hand",Path.Combine(folder,"missing.cur"));
                    bool missing=false;
                    try{sw.Change(null);}catch(IOException){missing=true;}
                    Check(missing && (string)k.GetValue("")=="Family3");
                }
            }finally{Registry.CurrentUser.DeleteSubKeyTree(id);}
        }
        Console.WriteLine("Isolated pointer checks passed: "+checks);
    }
}
