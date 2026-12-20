using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

partial class Translator : ApplicationContext {
    class PassiveOverlay : Form {
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams {
            get { var p=base.CreateParams; p.ExStyle |= 0x08000000 | 0x20; return p; }
        }
    }
    readonly NotifyIcon tray=new NotifyIcon();
    readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
    readonly Queue<string> lines=new Queue<string>();
    readonly JavaScriptSerializer json=new JavaScriptSerializer();
    readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ForeverTranslator");
    string key;
    bool reading;
    string SettingsFile { get { return Path.Combine(folder,"settings.json"); } }
    Translator() {
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        Directory.CreateDirectory(folder);
        LoadKey();
        tray.Icon=SystemIcons.Application; tray.Text="Forever Translator"; tray.Visible=true;
        var menu=new ContextMenuStrip();
        menu.Items.Add("История переводов",null,(s,e)=>OpenHistory());
        menu.Items.Add("Ввести ключ DeepL",null,(s,e)=>SetKey());
        menu.Items.Add("Выход",null,(s,e)=>ExitThread());
        tray.ContextMenuStrip=menu; tray.DoubleClick+=(s,e)=>OpenHistory();
        timer.Interval=120; timer.Tick+=(s,e)=>MatrixTick(); timer.Start();
    }
    void LoadKey() {
        try {
            if(!File.Exists(SettingsFile)) return;
            var data=json.Deserialize<Dictionary<string,object>>(File.ReadAllText(SettingsFile));
            key=Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String((string)data["key"]),null,DataProtectionScope.CurrentUser));
        } catch { key=null; }
    }
    void SetKey() {
        using(var form=new Form {Text="Ключ DeepL",Size=new Size(420,135),StartPosition=FormStartPosition.CenterScreen,TopMost=true}) {
            var box=new TextBox {UseSystemPasswordChar=true,Left=12,Top=12,Width=375};
            var save=new Button {Text="Сохранить",Left=12,Top=42};
            save.Click+=(s,e)=> {
                if(String.IsNullOrWhiteSpace(box.Text)) return;
                var bytes=ProtectedData.Protect(Encoding.UTF8.GetBytes(box.Text.Trim()),null,DataProtectionScope.CurrentUser);
                File.WriteAllText(SettingsFile,json.Serialize(new {key=Convert.ToBase64String(bytes)}));
                LoadKey(); form.Close();
            };
            form.Controls.Add(box); form.Controls.Add(save); form.ShowDialog();
        }
    }
    string Translate(string text,string target) {
        if(String.IsNullOrEmpty(key)) throw new InvalidOperationException("DeepL key missing");
        using(var client=new WebClient()) {
            client.Encoding=Encoding.UTF8;
            client.Headers[HttpRequestHeader.Authorization]="DeepL-Auth-Key "+key;
            client.Headers[HttpRequestHeader.ContentType]="application/x-www-form-urlencoded";
            string data="text="+Uri.EscapeDataString(text)+"&target_lang="+target;
            var response=json.Deserialize<Dictionary<string,object>>(client.UploadString("https://api-free.deepl.com/v2/translate","POST",data));
            return (string)((Dictionary<string,object>)((System.Collections.IList)response["translations"])[0])["text"];
        }
    }
    async void ReadNext() {
        reading=true; string line=lines.Dequeue();
        int tab=line.IndexOf('\t');
        string sender=tab>0?line.Substring(0,tab):"";
        string body=tab>0?line.Substring(tab+1):line;
        try {
            string translated=await Task.Run(()=>Translate(body,"RU"));
            string display=String.IsNullOrEmpty(sender)?translated:sender+": "+translated;
            RecordHistory(display);
            if(!wasAway && !HistoryVisible()) ShowToast(display);
        } catch { tray.Text="DeepL: ошибка сети или ключа"; }
        finally { reading=false; }
    }
    protected override void ExitThreadCore() {
        timer.Stop(); ClearToasts(); CloseHistory(); tray.Visible=false; tray.Dispose(); base.ExitThreadCore();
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
