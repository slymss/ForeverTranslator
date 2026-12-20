using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

partial class Translator {
    class Toast {
        public PassiveOverlay Window;
        public DateTime Expires;
    }
    readonly List<Toast> toasts=new List<Toast>();
    readonly Font toastFont=new Font("Segoe UI",12);
    void ShowToast(string text) {
        var area=Screen.PrimaryScreen.WorkingArea;
        var flags=TextFormatFlags.WordBreak | TextFormatFlags.NoPadding;
        var size=TextRenderer.MeasureText(text,toastFont,new Size(Math.Min(580,area.Width-40),400),flags);
        int width=Math.Min(area.Width-40,Math.Max(90,size.Width+28));
        int height=Math.Min(424,Math.Max(40,size.Height+24));
        var win=new PassiveOverlay {
            FormBorderStyle=FormBorderStyle.None, ShowInTaskbar=false, TopMost=true,
            StartPosition=FormStartPosition.Manual, BackColor=Color.FromArgb(25,25,30), Opacity=.90,
            Size=new Size(width,height)
        };
        var label=new Label {Text=text,Font=toastFont,ForeColor=Color.White,Dock=DockStyle.Fill,Padding=new Padding(10)};
        win.Controls.Add(label);
        toasts.Add(new Toast {Window=win,Expires=DateTime.UtcNow.AddSeconds(15)});
        UpdateToasts();
        win.Show();
    }
    void UpdateToasts() {
        var area=Screen.PrimaryScreen.WorkingArea;
        while(toasts.Count>5) { toasts[0].Window.Dispose(); toasts.RemoveAt(0); }
        int bottom=area.Bottom-90;
        for(int i=toasts.Count-1;i>=0;i--) {
            var t=toasts[i];
            if(t.Expires<=DateTime.UtcNow || bottom-t.Window.Height<area.Top+20) {
                t.Window.Dispose(); toasts.RemoveAt(i); continue;
            }
            bottom-=t.Window.Height;
            t.Window.Location=new Point(area.Left+(area.Width-t.Window.Width)/2,bottom);
            bottom-=6;
        }
    }
    void ClearToasts() {
        foreach(var t in toasts) t.Window.Dispose();
        toasts.Clear(); toastFont.Dispose();
    }
}
