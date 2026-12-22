using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

partial class Translator {
    class PreferencesData {
        public Dictionary<string,bool> Channels { get; set; }
        public bool? Glossary { get; set; }
        public bool? FreeMove { get; set; }
        public int? ToastX { get; set; }
        public int? ToastY { get; set; }
    }
    readonly string[] channelNames={"SAY","YELL","PARTY","GUILD","WHISPER"};
    readonly string[] channelLabels={"Сказать","Крик","Группа","Гильдия","Личные сообщения"};
    PreferencesData preferences=new PreferencesData();
    string PreferencesFile { get { return Path.Combine(folder,"preferences.json"); } }
    void LoadPreferences() {
        try {
            if(File.Exists(PreferencesFile))
                preferences=json.Deserialize<PreferencesData>(File.ReadAllText(PreferencesFile)) ?? new PreferencesData();
        } catch { preferences=new PreferencesData(); }
        if(preferences.Channels==null) preferences.Channels=new Dictionary<string,bool>();
        foreach(string ch in channelNames)
            if(!preferences.Channels.ContainsKey(ch)) preferences.Channels[ch]=true;
    }
    void SavePreferences() {
        try { File.WriteAllText(PreferencesFile,json.Serialize(preferences)); }
        catch { ShowToast("Не удалось сохранить настройки."); }
    }
    bool FreeMove { get { return preferences.FreeMove ?? false; } }
    void UpdateToastInteraction() {
        if(!FreeMove) { draggingToast=false; }
        foreach(var toast in toasts) {
            toast.Window.SetInteractive(FreeMove);
            SetDragCursor(toast.Window);
        }
    }
    void SetDragCursor(Control control) {
        control.Cursor=FreeMove?Cursors.SizeAll:Cursors.Default;
        foreach(Control child in control.Controls) SetDragCursor(child);
    }
    bool ChannelEnabled(string channel) {
        bool value;
        return preferences.Channels!=null && preferences.Channels.TryGetValue(channel,out value) && value;
    }
    void AddChannelMenu(ContextMenuStrip menu) {
        var channels=new ToolStripMenuItem("Переводить входящие каналы");
        for(int i=0;i<channelNames.Length;i++) {
            string channel=channelNames[i];
            var item=new ToolStripMenuItem(channelLabels[i]) {CheckOnClick=true,Checked=ChannelEnabled(channel)};
            item.CheckedChanged+=(s,e)=>{ preferences.Channels[channel]=item.Checked; SavePreferences(); };
            channels.DropDownItems.Add(item);
        }
        menu.Items.Add(channels);
        var glossary=new ToolStripMenuItem("Подсказки WoW для DeepL") {CheckOnClick=true,Checked=preferences.Glossary ?? true};
        glossary.CheckedChanged+=(s,e)=>{ preferences.Glossary=glossary.Checked; SavePreferences(); };
        menu.Items.Add(glossary);
        var move=new ToolStripMenuItem("Свободное перемещение уведомлений") {CheckOnClick=true,Checked=FreeMove};
        move.CheckedChanged+=(s,e)=>{ preferences.FreeMove=move.Checked; SavePreferences(); UpdateToastInteraction(); };
        menu.Items.Add(move);
        menu.Items.Add("Показать пример уведомления",null,(s,e)=>ShowToastPreview());
        menu.Items.Add("Сбросить положение уведомлений",null,(s,e)=>{
            preferences.ToastX=null; preferences.ToastY=null; SavePreferences(); UpdateToasts(); ShowToastPreview();
        });
    }
    Rectangle ToastArea() {
        if(preferences.ToastX.HasValue && preferences.ToastY.HasValue)
            return Screen.FromPoint(new Point(preferences.ToastX.Value,preferences.ToastY.Value)).WorkingArea;
        return Screen.PrimaryScreen.WorkingArea;
    }
    Point ToastAnchor(Rectangle area) {
        int x=preferences.ToastX ?? (area.Left+area.Width/2);
        int y=preferences.ToastY ?? (area.Bottom-90);
        return new Point(Math.Max(area.Left,Math.Min(area.Right-1,x)),Math.Max(area.Top+45,Math.Min(area.Bottom,y)));
    }
    bool draggingToast;
    Point dragMouse, dragAnchor;
    void EnableToastDrag(Form window, params Control[] labels) {
        SetDragCursor(window);
        MouseEventHandler down=(s,e)=>{
            if(!FreeMove || e.Button!=MouseButtons.Left) return;
            draggingToast=true; dragMouse=Control.MousePosition;
            dragAnchor=ToastAnchor(ToastArea());
            ((Control)s).Capture=true;
        };
        MouseEventHandler move=(s,e)=>{
            if(!draggingToast) return;
            Point m=Control.MousePosition;
            preferences.ToastX=dragAnchor.X+m.X-dragMouse.X;
            preferences.ToastY=dragAnchor.Y+m.Y-dragMouse.Y;
            UpdateToasts();
        };
        MouseEventHandler up=(s,e)=>{
            if(!draggingToast) return;
            draggingToast=false; ((Control)s).Capture=false; SavePreferences();
        };
        var controls=new List<Control>(labels); controls.Add(window);
        foreach(Control c in controls) {
            c.Cursor=FreeMove?Cursors.SizeAll:Cursors.Default;
            c.MouseDown+=down; c.MouseMove+=move; c.MouseUp+=up;
        }
    }
}
