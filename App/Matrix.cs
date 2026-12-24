using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

partial class Translator {
    [StructLayout(LayoutKind.Sequential)] struct ClientRect { public int Left,Top,Right,Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct ScreenPoint { public int X,Y; }
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out ClientRect r);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref ScreenPoint p);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    IntPtr gameHandle;
    DateTime nextLookup;
    IntPtr FindGameWindow() {
        if(gameHandle!=IntPtr.Zero && IsWindow(gameHandle)) return IsIconic(gameHandle)?IntPtr.Zero:gameHandle;
        if(DateTime.UtcNow<nextLookup) return IntPtr.Zero;
        nextLookup=DateTime.UtcNow.AddSeconds(2);
        foreach(var process in Process.GetProcessesByName("Wow")) {
            using(process) {
                try {
                    IntPtr window=process.MainWindowHandle;
                    if(window!=IntPtr.Zero && !IsIconic(window)) {
                        var title=new StringBuilder(256); GetWindowText(window,title,256);
                        if(title.ToString().IndexOf("World of Warcraft",StringComparison.OrdinalIgnoreCase)>=0) { gameHandle=window; return window; }
                    }
                } catch { }
            }
        }
        return IntPtr.Zero;
    }
    class Assembly {
        public byte[][] Parts;
        public DateTime Seen;
        public bool Replayed;
    }
    readonly Dictionary<int,Assembly> fragments=new Dictionary<int,Assembly>();
    readonly Dictionary<int,DateTime> delivered=new Dictionary<int,DateTime>();
    readonly Queue<int> deliveredOrder=new Queue<int>();
    int matrixX=-1, matrixY=-1;
    void MatrixTick() {
        UpdateToasts();
        if(!sending && outgoing.Count>0) SendToClipboard();
        if(!reading && lines.Count>0 && !String.IsNullOrEmpty(key)) ReadNext();
        IntPtr h=FindGameWindow();
        TrackFocus(h);
        if(h==IntPtr.Zero) return;
        ClientRect r; if(!GetClientRect(h,out r)) return;
        const int captureSize=64;
        if(r.Right-r.Left<captureSize || r.Bottom-r.Top<captureSize) return;
        var p=new ScreenPoint {X=r.Right-captureSize,Y=r.Bottom-captureSize};
        if(!ClientToScreen(h,ref p)) return;
        try {
            byte[] data;
            using(var bmp=new Bitmap(captureSize,captureSize,PixelFormat.Format32bppArgb)) {
                using(var g=Graphics.FromImage(bmp)) g.CopyFromScreen(p.X,p.Y,0,0,bmp.Size);
                var locked=bmp.LockBits(new Rectangle(0,0,captureSize,captureSize),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
                try {
                    if(locked.Stride<0) return;
                    var pixels=new byte[locked.Stride*captureSize];
                    Marshal.Copy(locked.Scan0,pixels,0,pixels.Length);
                    if(!MatrixDecoder.Find(pixels,captureSize,captureSize,locked.Stride,ref matrixX,ref matrixY,out data)) return;
                } finally { bmp.UnlockBits(locked); }
            }
            if(data[0]!=70 || data[1]!=84) return;
            int id=data[2]*256+data[3], index=data[4], wireTotal=data[5], total=wireTotal&127, length=data[6];
            bool replayed=(wireTotal&128)!=0;
            if(id==0 || total==0 || total>16 || index>=total || length>77) return;
            int sum=data[2]+data[3]+index+wireTotal+length;
            for(int i=0;i<length;i++) sum+=data[8+i];
            if((sum&255)!=data[7]) return;
            DateTime now=DateTime.UtcNow;
            if(delivered.ContainsKey(id)) return;
            if(!fragments.ContainsKey(id) || fragments[id].Parts.Length!=total)
                fragments[id]=new Assembly {Parts=new byte[total][],Seen=now};
            var a=fragments[id]; a.Seen=now; a.Replayed |= replayed;
            a.Parts[index]=new byte[length]; Array.Copy(data,8,a.Parts[index],0,length);
            foreach(var part in a.Parts) if(part==null) return;
            var buffer=new List<byte>(); foreach(var part in a.Parts) buffer.AddRange(part);
            string text=new UTF8Encoding(false,true).GetString(buffer.ToArray());
            int tab=text.IndexOf('\t'); if(tab<1 || tab==text.Length-1) return;
            string sender=text.Substring(0,tab), message=text.Substring(tab+1);
            if(sender=="!STATUS") {
                chatStatus=message=="locked"?"Клиент ограничивает отправку":message=="open"?"Общего ограничения нет":"Проверка недоступна";
                chatStatusTime=now;
            } else if(sender=="!TEST") {
                RunBridgeTest(message);
            } else if(sender=="!OUT") {
                if(outgoing.Count<30) outgoing.Enqueue(message);
            } else if(lines.Count<30) lines.Enqueue((a.Replayed?"!REPLAY|":"")+sender+"\t"+message);
            delivered[id]=now; deliveredOrder.Enqueue(id); fragments.Remove(id);
            while(deliveredOrder.Count>512) delivered.Remove(deliveredOrder.Dequeue());
            var stale=new List<int>();
            foreach(var item in fragments) if((now-item.Value.Seen).TotalSeconds>30) stale.Add(item.Key);
            foreach(int n in stale) fragments.Remove(n);
        } catch(Exception) { }
    }
}
