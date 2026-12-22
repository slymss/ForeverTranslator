using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Translator {
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    Process ocr;
    Rectangle chatRegion, whisperRegion;
    bool ocrBusy, baseline;
    string diagnostic="Ожидание окна WoW.", lastRecognized="";
    HashSet<string> previous = new HashSet<string>();
    string RegionFile { get { return Path.Combine(folder,"regions.txt"); } }
    void InitOcr() {
        var a=Screen.PrimaryScreen.Bounds;
        chatRegion=new Rectangle(a.Left+25,a.Bottom-200,455,185);
        try {
            if(File.Exists(RegionFile)) {
                string[] rows=File.ReadAllLines(RegionFile);
                if(rows.Length>0) chatRegion=ParseRegion(rows[0]);
                if(rows.Length>1) whisperRegion=ParseRegion(rows[1]);
            }
        } catch { }
    }
    Rectangle ParseRegion(string s) {
        var p=s.Split(','); if(p.Length!=4) return Rectangle.Empty;
        return new Rectangle(Int32.Parse(p[0]),Int32.Parse(p[1]),Int32.Parse(p[2]),Int32.Parse(p[3]));
    }
    string RegionString(Rectangle r) { return r.X+","+r.Y+","+r.Width+","+r.Height; }
    class Picker : Form {
        Point start; bool dragging;
        public Rectangle Selected;
        public Picker() {
            FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.Manual;
            Bounds=SystemInformation.VirtualScreen; TopMost=true; BackColor=Color.Black; Opacity=.35;
            Cursor=Cursors.Cross; ShowInTaskbar=false; KeyPreview=true; DoubleBuffered=true;
        }
        protected override void OnKeyDown(KeyEventArgs e) { if(e.KeyCode==Keys.Escape) { DialogResult=DialogResult.Cancel; Close(); } base.OnKeyDown(e); }
        protected override void OnMouseDown(MouseEventArgs e) { start=e.Location; dragging=true; Selected=Rectangle.Empty; }
        protected override void OnMouseMove(MouseEventArgs e) {
            if(!dragging) return;
            Selected=Rectangle.FromLTRB(Math.Min(start.X,e.X),Math.Min(start.Y,e.Y),Math.Max(start.X,e.X),Math.Max(start.Y,e.Y)); Invalidate();
        }
        protected override void OnMouseUp(MouseEventArgs e) {
            dragging=false;
            if(Selected.Width>=60 && Selected.Height>=20) {
                Selected.Offset(Bounds.Left,Bounds.Top); DialogResult=DialogResult.OK; Close();
            }
        }
        protected override void OnPaint(PaintEventArgs e) { if(dragging) e.Graphics.DrawRectangle(Pens.White,Selected); base.OnPaint(e); }
    }
    void SelectRegion(bool whisper) {
        using(var picker=new Picker()) {
            if(picker.ShowDialog()!=DialogResult.OK) return;
            if(whisper) whisperRegion=picker.Selected; else chatRegion=picker.Selected;
            File.WriteAllLines(RegionFile,new[]{RegionString(chatRegion),RegionString(whisperRegion)});
            previous.Clear(); baseline=false;
        }
    }
    string CaptureRegion(Rectangle region) {
        if(region.Width<60 || region.Height<20) return null;
        using(var bmp=new Bitmap(region.Width,region.Height)) {
            using(var g=Graphics.FromImage(bmp)) g.CopyFromScreen(region.Location,Point.Empty,region.Size);
            // WoW uses small colored glyphs on a dark background.
            using(var mono=new Bitmap(bmp.Width,bmp.Height))
            using(var large=new Bitmap(bmp.Width*2,bmp.Height*2)) {
                for(int y=0;y<bmp.Height;y++) for(int x=0;x<bmp.Width;x++) {
                    var c=bmp.GetPixel(x,y);
                    int light=Math.Max(c.R,Math.Max(c.G,c.B));
                    mono.SetPixel(x,y,light>=125?Color.Black:Color.White);
                }
                using(var g=Graphics.FromImage(large)) {
                    g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(mono,0,0,large.Width,large.Height);
                }
                using(var ms=new MemoryStream()) { large.Save(ms,ImageFormat.Png); return Convert.ToBase64String(ms.ToArray()); }
            }
        }
    }
    string Recognize(string image) {
        if(image==null) return "";
        if(ocr==null || ocr.HasExited) {
            var start=new ProcessStartInfo("powershell.exe",
                "-NoProfile -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -File \""+
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"OcrWorker.ps1")+"\"");
            start.UseShellExecute=false; start.CreateNoWindow=true;
            start.RedirectStandardInput=true; start.RedirectStandardOutput=true;
            ocr=Process.Start(start);
            if(ocr.StandardOutput.ReadLine()!="READY") throw new Exception("Windows OCR недоступен");
        }
        ocr.StandardInput.WriteLine(image); ocr.StandardInput.Flush();
        string reply=ocr.StandardOutput.ReadLine();
        if(reply==null || reply=="ERROR") throw new Exception("Ошибка Windows OCR");
        if(reply.Length==0) return "";
        return Encoding.UTF8.GetString(Convert.FromBase64String(reply));
    }
    async void OcrTick() {
        if(ocrBusy) return;
        var title=new StringBuilder(256); GetWindowText(GetForegroundWindow(),title,256);
        if(title.ToString().IndexOf("World of Warcraft",StringComparison.OrdinalIgnoreCase)<0) {
            if(!baseline) diagnostic="Ожидание WoW. Активное окно: "+title; return;
        }
        ocrBusy=true;
        try {
            string main=CaptureRegion(chatRegion), whisper=CaptureRegion(whisperRegion);
            var texts=await Task.Run(()=>new[]{Recognize(main),Recognize(whisper)});
            lastRecognized=texts[0]+"\n--- ЛС ---\n"+texts[1];
            int accepted=0;
            var current=new HashSet<string>();
            for(int i=0;i<texts.Length;i++) {
                foreach(string raw in texts[i].Split('\n')) {
                    string line=raw.Trim(); if(line.Length<4) continue;
                    string message=null;
                    if(i==1) {
                        var m=Regex.Match(line,@"\]\s*:\s*(.+)");
                        if(m.Success) message=m.Groups[1].Value;
                    } else {
                        var m=Regex.Match(line,@"(?:\[|\||I)\s*(?:S|Y|P|G|W|С|К|Г|П|Say|Yell|Party|Guild|Whisper)\s*(?:\]|\||I).*?(?:\]\s*:\s*|:\s+)(.+)",RegexOptions.IgnoreCase);
                        if(m.Success) message=m.Groups[1].Value;
                    }
                    if(message==null || !Regex.IsMatch(message,@"[A-Za-z]{3}") || Regex.IsMatch(message,@"[А-Яа-яЁё]")) continue;
                    string id=i+":"+line;
                    if(!current.Add(id)) continue;
                    if(baseline && !previous.Contains(id) && lines.Count<30) { lines.Enqueue(message); accepted++; }
                }
            }
            previous=current; baseline=true;
            diagnostic="Распознавание выполнено. Новых сообщений принято: "+accepted+
                ". Строк с подходящими метками: "+current.Count+". Ключ: "+(String.IsNullOrEmpty(key)?"нет":"есть");
            if(!reading && lines.Count>0 && !String.IsNullOrEmpty(key)) ReadNext();
        } catch(Exception ex) { diagnostic="Ошибка распознавания: "+ex.Message; tray.Text="Ошибка распознавания Windows"; }
        finally { ocrBusy=false; }
    }
    void StopOcr() {
        if(ocr!=null) { try { if(!ocr.HasExited) ocr.Kill(); ocr.Dispose(); } catch { } }
    }
    void ShowDiagnostics() {
        using(var f=new Form {Text="Диагностика переводчика",Size=new Size(650,430),StartPosition=FormStartPosition.CenterScreen,TopMost=true}) {
            var box=new TextBox {Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Both,
                Text=diagnostic+"\r\nОбласть чата: "+chatRegion+"\r\nОбласть ЛС: "+whisperRegion+"\r\n\r\nРаспознанный текст:\r\n"+lastRecognized};
            f.Controls.Add(box); f.ShowDialog();
        }
    }
}
