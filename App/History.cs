using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

partial class Translator {
    class HistoryWindow : Form {
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams {
            get { var p=base.CreateParams; p.ExStyle |= 0x08000000; return p; }
        }
    }
    readonly List<string> historyLines=new List<string>();
    HistoryWindow historyWindow;
    TextBox historyBox;
    bool hadGame, wasAway, unreadAway, historyWasOpen;
    DateTime recoverUntil, awaySince;
    void TrackFocus(IntPtr game) {
        if(historyWindow!=null && historyWindow.Visible && GetForegroundWindow()==historyWindow.Handle) return;
        bool focused=game!=IntPtr.Zero && GetForegroundWindow()==game;
        if(focused) {
            if(hadGame && wasAway) {
                recoverUntil=DateTime.UtcNow.AddSeconds(90);
                if(unreadAway || historyWasOpen || (DateTime.UtcNow-awaySince).TotalSeconds>=3) OpenHistory();
                historyWasOpen=false;
            }
            hadGame=true; wasAway=false;
        } else if(hadGame && !wasAway) {
            wasAway=true; awaySince=DateTime.UtcNow;
            if(historyWindow!=null && historyWindow.Visible) { historyWasOpen=true; historyWindow.Hide(); }
        }
    }
    void RecordHistory(string text) {
        historyLines.Add(DateTime.Now.ToString("HH:mm:ss")+"  "+text);
        if(historyLines.Count>100) historyLines.RemoveAt(0);
        if(wasAway) unreadAway=true;
        if(historyWindow!=null && historyWindow.Visible) RefreshHistory();
        else if(!wasAway && DateTime.UtcNow<recoverUntil) OpenHistory();
    }
    bool HistoryVisible() { return historyWindow!=null && historyWindow.Visible; }
    void RefreshHistory() {
        if(historyBox==null) return;
        historyBox.Lines=historyLines.ToArray();
        historyBox.SelectionStart=historyBox.TextLength; historyBox.ScrollToCaret();
    }
    void OpenHistory() {
        if(historyWindow==null || historyWindow.IsDisposed) {
            var area=Screen.PrimaryScreen.WorkingArea;
            historyWindow=new HistoryWindow {
                Text="История переводов", TopMost=true, ShowInTaskbar=false,
                StartPosition=FormStartPosition.Manual,
                Bounds=new Rectangle(area.Right-470,area.Top+70,450,300)
            };
            historyBox=new TextBox {Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill};
            var close=new Button {Text="Прочитано · закрыть",Dock=DockStyle.Bottom,Height=30};
            close.Click+=(s,e)=>{ unreadAway=false; recoverUntil=DateTime.MinValue; historyWindow.Hide(); };
            historyWindow.Controls.Add(historyBox); historyWindow.Controls.Add(close);
            historyWindow.FormClosing+=(s,e)=>{ if(e.CloseReason==CloseReason.UserClosing) {
                e.Cancel=true; unreadAway=false; recoverUntil=DateTime.MinValue; historyWindow.Hide();
            }};
        }
        RefreshHistory();
        if(historyLines.Count==0 && historyBox!=null)
            historyBox.Text="Переводов пока нет. Для получения сообщений нужен включённый Overlay Bridge.";
        if(!historyWindow.Visible) historyWindow.Show();
    }
    void CloseHistory() { if(historyWindow!=null) historyWindow.Dispose(); }
}
