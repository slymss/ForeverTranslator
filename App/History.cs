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
    class HistoryEntry { public string Text, Sender, ClassName; }
    readonly List<HistoryEntry> historyLines=new List<HistoryEntry>();
    HistoryWindow historyWindow;
    RichTextBox historyBox;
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
    void RecordHistory(string text, string sender, string className) {
        historyLines.Add(new HistoryEntry {Text=DateTime.Now.ToString("HH:mm:ss")+"  "+text,Sender=sender,ClassName=className});
        if(historyLines.Count>100) historyLines.RemoveAt(0);
        if(wasAway) unreadAway=true;
        if(historyWindow!=null && historyWindow.Visible) RefreshHistory();
        else if(!wasAway && DateTime.UtcNow<recoverUntil) OpenHistory();
    }
    bool HistoryVisible() { return historyWindow!=null && historyWindow.Visible; }
    void RefreshHistory() {
        if(historyBox==null) return;
        historyBox.Clear();
        foreach(var entry in historyLines) {
            int start=entry.Text.IndexOf("  ",StringComparison.Ordinal)+2;
            historyBox.SelectionColor=Color.White;
            if(start>=2 && !String.IsNullOrEmpty(entry.Sender) && entry.Text.Length>=start+entry.Sender.Length) {
                historyBox.AppendText(entry.Text.Substring(0,start));
                historyBox.SelectionColor=ClassColor(entry.ClassName); historyBox.AppendText(entry.Sender);
                historyBox.SelectionColor=Color.White; historyBox.AppendText(entry.Text.Substring(start+entry.Sender.Length)+"\n");
            } else historyBox.AppendText(entry.Text+"\n");
        }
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
            historyBox=new RichTextBox {ReadOnly=true,BackColor=Color.FromArgb(25,25,30),ForeColor=Color.White,ScrollBars=RichTextBoxScrollBars.Vertical,Dock=DockStyle.Fill};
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
