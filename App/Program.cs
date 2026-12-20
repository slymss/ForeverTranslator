using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Translator : ApplicationContext {
    class PassiveOverlay : Form {
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams {
            get { var p=base.CreateParams; p.ExStyle |= 0x08000000; return p; }
        }
    }
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Form panel = new Form(), overlay = new PassiveOverlay();
    readonly TextBox input = new TextBox(), result = new TextBox();
    readonly Label state = new Label(), incoming = new Label();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly JavaScriptSerializer json = new JavaScriptSerializer();
    readonly Queue<string> lines = new Queue<string>();
    string key;
    bool busy, reading;
    readonly string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ForeverTranslator");
    public Translator() {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        Directory.CreateDirectory(folder);
        LoadKey();
        LoadPreferences();
        panel.Text = "Переводчик"; panel.Size = new Size(490,320);
        panel.StartPosition = FormStartPosition.CenterScreen; panel.TopMost = true;
        input.Multiline = true; input.SetBounds(12,12,450,85);
        var translate = new Button {Text="Перевести и скопировать"}; translate.SetBounds(12,102,220,32);
        result.Multiline = true; result.ReadOnly = true; result.SetBounds(12,140,450,75);
        state.SetBounds(12,220,450,45);
        panel.Controls.AddRange(new Control[]{input,translate,result,state});
        translate.Click += async (s,e) => await Outgoing();
        input.KeyDown += async (s,e) => {
            if(e.KeyCode == Keys.Back && e.Control) {
                e.SuppressKeyPress=true;
                DeletePreviousWord(input);
            } else if(e.KeyCode == Keys.Enter && e.Control) {
                e.SuppressKeyPress=true; await Outgoing();
            }
        };
        panel.FormClosing += (s,e) => { if(e.CloseReason == CloseReason.UserClosing) { e.Cancel=true; panel.Hide(); } };
        overlay.FormBorderStyle = FormBorderStyle.None; overlay.ShowInTaskbar=false; overlay.TopMost=true;
        overlay.StartPosition=FormStartPosition.Manual; overlay.BackColor=Color.FromArgb(25,25,30); overlay.Opacity=.88;
        var area=Screen.PrimaryScreen.WorkingArea; overlay.Bounds=new Rectangle(area.Left+20,area.Bottom-150,Math.Min(620,area.Width-40),120);
        incoming.Dock=DockStyle.Fill; incoming.ForeColor=Color.White; incoming.Padding=new Padding(10); incoming.Font=new Font("Segoe UI",12);
        overlay.Controls.Add(incoming);
        tray.Icon=SystemIcons.Application; tray.Text="Forever Translator"; tray.Visible=true;
        var menu=new ContextMenuStrip();
        menu.Items.Add("Открыть переводчик",null,(s,e)=>Open());
        menu.Items.Add("История переводов",null,(s,e)=>OpenHistory());
        AddChannelMenu(menu);
        menu.Items.Add("Ввести ключ DeepL",null,(s,e)=>SetKey());
        menu.Items.Add("Выход",null,(s,e)=>ExitThread());
        tray.ContextMenuStrip=menu; tray.DoubleClick+=(s,e)=>Open();
        timer.Interval=120; timer.Tick+=(s,e)=>Tick(); timer.Start();
    }
    static void DeletePreviousWord(TextBox box) {
        int end=box.SelectionStart;
        if(box.SelectionLength>0) { box.SelectedText=""; return; }
        if(end==0) return;
        string text=box.Text;
        int start=end;
        while(start>0 && Char.IsWhiteSpace(text[start-1])) start--;
        if(start>0) {
            bool word=Char.IsLetterOrDigit(text[start-1]) || text[start-1]=='_';
            do { start--; }
            while(start>0 && !Char.IsWhiteSpace(text[start-1]) &&
                (Char.IsLetterOrDigit(text[start-1]) || text[start-1]=='_')==word);
        }
        box.Select(start,end-start);
        box.SelectedText="";
    }
    void LoadKey() {
        try {
            string file=Path.Combine(folder,"settings.json");
            if(!File.Exists(file)) return;
            var data=json.Deserialize<Dictionary<string,object>>(File.ReadAllText(file));
            key=Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String((string)data["key"]),null,DataProtectionScope.CurrentUser));
        } catch { key=null; }
    }
    void SetKey() {
        using(var f=new Form {Text="Ключ DeepL",Size=new Size(420,130),StartPosition=FormStartPosition.CenterScreen,TopMost=true}) {
            var box=new TextBox {UseSystemPasswordChar=true,Left=12,Top=12,Width=375};
            var save=new Button {Text="Сохранить",Left=12,Top=42};
            save.Click+=(s,e)=>{ if(String.IsNullOrWhiteSpace(box.Text)) return;
                var bytes=ProtectedData.Protect(Encoding.UTF8.GetBytes(box.Text.Trim()),null,DataProtectionScope.CurrentUser);
                File.WriteAllText(Path.Combine(folder,"settings.json"),json.Serialize(new {key=Convert.ToBase64String(bytes)}));
                LoadKey(); f.Close(); };
            f.Controls.Add(box); f.Controls.Add(save); f.ShowDialog();
        }
    }
    void Open() { panel.Show(); panel.Activate(); input.Focus(); }
    string Translate(string text,string target) {
        string local;
        if(TryShortTranslation(text,target,out local)) return local;
        if(String.IsNullOrEmpty(key)) throw new Exception("Нет ключа. Укажите его через значок в трее.");
        using(var client=new WebClient()) {
            client.Encoding=Encoding.UTF8;
            client.Headers[HttpRequestHeader.Authorization]="DeepL-Auth-Key "+key;
            client.Headers[HttpRequestHeader.ContentType]="application/x-www-form-urlencoded";
            string data="text="+Uri.EscapeDataString(text)+"&target_lang="+target;
            string context=GlossaryContext(text);
            if(context.Length>0) data+="&context="+Uri.EscapeDataString(context);
            var response=json.Deserialize<Dictionary<string,object>>(client.UploadString("https://api-free.deepl.com/v2/translate","POST",data));
            var translations=(System.Collections.IList)response["translations"];
            return (string)((Dictionary<string,object>)translations[0])["text"];
        }
    }
    async Task Outgoing() {
        if(busy || String.IsNullOrWhiteSpace(input.Text)) return;
        busy=true; string text=input.Text; state.Text="Перевожу…";
        try {
            string translated=await Task.Run(()=>Translate(text,"EN-US"));
            result.Text=translated; Clipboard.SetText(translated);
            state.Text="Скопировано. Вставьте в чат WoW через Ctrl+V.";
            panel.Hide();
        } catch(Exception) { state.Text="Ошибка перевода или буфера. Проверьте ключ, квоту и сеть."; }
        finally { busy=false; }
    }
    void Tick() { MatrixTick(); }
    async void ReadNext() {
        reading=true; string line=lines.Dequeue();
        int tab=line.IndexOf('\t');
        string sender=tab>0?line.Substring(0,tab):"";
        string body=tab>0?line.Substring(tab+1):line;
        int separator=sender.IndexOf('|');
        if(separator<1) { reading=false; return; }
        string channel=sender.Substring(0,separator);
        sender=sender.Substring(separator+1);
        string className="UNKNOWN";
        int classSeparator=sender.IndexOf('|');
        if(classSeparator>0) { className=sender.Substring(0,classSeparator); sender=sender.Substring(classSeparator+1); }
        if(!ChannelEnabled(channel)) { reading=false; return; }
        try {
            string translated=await Task.Run(()=>Translate(body,"RU"));
            if(!ChannelEnabled(channel)) return;
            string display=String.IsNullOrEmpty(sender)?translated:sender+": "+translated;
            RecordHistory(display,sender,className);
            if(!wasAway && !HistoryVisible()) ShowToast(translated,sender,className);
        } catch(Exception) { tray.Text="DeepL: ошибка сети или ключа"; }
        finally { reading=false; }
    }
    protected override void ExitThreadCore() {
        timer.Stop(); ClearToasts(); CloseHistory(); tray.Visible=false; tray.Dispose(); panel.Dispose(); overlay.Dispose(); base.ExitThreadCore();
    }
    [STAThread] static void Main() {
        SetProcessDPIAware();
        bool created;
        using(var mutex=new Mutex(true,"Local\\ForeverTranslatorOverlay",out created)) {
            if(!created) return;
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            Application.Run(new Translator());
        }
    }
}
