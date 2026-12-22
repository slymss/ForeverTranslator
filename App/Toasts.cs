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
    void ShowToast(string text, string sender=null, string className=null) {
        var area=ToastArea();
        var flags=TextFormatFlags.WordBreak | TextFormatFlags.NoPadding;
        var size=TextRenderer.MeasureText(text,toastFont,new Size(Math.Min(580,area.Width-40),400),flags);
        int width=Math.Min(area.Width-40,Math.Max(90,size.Width+28));
        int height=Math.Min(450,Math.Max(40,size.Height+24)+(String.IsNullOrEmpty(sender)?0:27));
        var win=new PassiveOverlay {
            FormBorderStyle=FormBorderStyle.None, ShowInTaskbar=false, TopMost=true,
            StartPosition=FormStartPosition.Manual, BackColor=Color.FromArgb(25,25,30), Opacity=.90,
            Size=new Size(width,height)
        };
        win.SetInteractive(FreeMove);
        var label=new Label {Text=text,Font=toastFont,ForeColor=Color.White,Dock=DockStyle.Fill,Padding=new Padding(10)};
        win.Controls.Add(label);
        if(!String.IsNullOrEmpty(sender)) {
            var nameLabel=new Label {Text=sender,Font=toastFont,ForeColor=ClassColor(className),Dock=DockStyle.Top,Height=27,Padding=new Padding(10,3,10,0),AutoEllipsis=true};
            label.Padding=new Padding(10,0,10,8); win.Controls.Add(nameLabel);
            EnableToastDrag(win,label,nameLabel);
        } else EnableToastDrag(win,label);
        toasts.Add(new Toast {Window=win,Expires=DateTime.UtcNow.AddSeconds(15)});
        UpdateToasts();
        win.Show();
    }
    void ShowToastPreview() {
        ShowToast(FreeMove?"Перетащите меня мышью — положение сохранится.":"Для перемещения включите свободное перемещение в трее.");
        if(toasts.Count>0) toasts[toasts.Count-1].Expires=DateTime.UtcNow.AddMinutes(2);
    }
    void UpdateToasts() {
        var area=ToastArea();
        while(toasts.Count>5) { toasts[0].Window.Dispose(); toasts.RemoveAt(0); }
        Point anchor=ToastAnchor(area);
        int bottom=Math.Max(anchor.Y,area.Top+20+(toasts.Count>0?toasts[toasts.Count-1].Window.Height:40));
        for(int i=toasts.Count-1;i>=0;i--) {
            var t=toasts[i];
            if((!draggingToast && t.Expires<=DateTime.UtcNow) || bottom-t.Window.Height<area.Top+20) {
                t.Window.Dispose(); toasts.RemoveAt(i); continue;
            }
            bottom-=t.Window.Height;
            t.Window.Location=new Point(Math.Max(area.Left,Math.Min(area.Right-t.Window.Width,anchor.X-t.Window.Width/2)),bottom);
            bottom-=6;
        }
    }
    void ClearToasts() {
        foreach(var t in toasts) t.Window.Dispose();
        toasts.Clear(); toastFont.Dispose();
    }
}
