using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

internal static class Payload {
    internal static readonly string[] Themes={"Lights","Retro","Frost"};
    internal static readonly string[] Roles="Arrow.ani Help.cur AppStarting.ani Wait.ani Crosshair.cur IBeam.cur NWPen.cur No.cur SizeNS.cur SizeWE.cur SizeNWSE.cur SizeNESW.cur SizeAll.cur UpArrow.cur Hand.cur Pin.cur Person.cur".Split();
    internal static readonly string[] Extra="ArrowDown.cur HandDown.cur ArrowGrab.cur HandGrab.cur ArrowUp.ani HandUp.ani".Split();
    internal static string Mapping(string dest,string theme){
        return String.Join(",",Roles.Select(f=>Path.Combine(dest,theme,f)));
    }
    internal static Stream Resource(string name){
        var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        if(s==null)throw new InvalidDataException(name);
        return s;
    }
    internal static void Copy(string name,string path){
        using(var source=Resource(name))
        using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write))source.CopyTo(file);
    }
    internal static string Hash(Stream stream){
        using(stream)using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
    }
    internal static void Check(string path){
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
            throw new IOException(L.T("Путь перенаправлен. Операция отменена.","Redirected path. Operation cancelled."));
    }
}
