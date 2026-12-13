using System.Threading;
internal sealed class SetupGuard : System.IDisposable {
    readonly Mutex mutex;
    SetupGuard(){
        bool only;
        mutex=new Mutex(true,L.AppMutex+".Setup",out only);
        if(!only){mutex.Dispose();throw new System.IO.IOException("PixelClick is busy.");}
    }
    internal static SetupGuard Acquire(){return new SetupGuard();}
    public void Dispose(){mutex.ReleaseMutex();mutex.Dispose();}
}
