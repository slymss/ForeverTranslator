using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Translator {
    readonly Queue<string> outgoing=new Queue<string>();
    bool sending;
    void SaveBridgeTestResult(string result) {
        try { System.IO.File.WriteAllText(System.IO.Path.Combine(folder,"bridge-test.txt"),DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+" "+result); } catch { }
    }
    async void RunBridgeTest(string sample) {
        try {
            string result=await Task.Run(()=>Translate(sample,"EN-US"));
            SaveBridgeTestResult("OK: "+result);
            ShowToast("Проверка связи и перевода: "+result);
        } catch (Exception ex) { SaveBridgeTestResult("DeepL error: "+ex.GetType().Name); ShowToast("Связь с игрой есть. Ошибка DeepL или ключа."); }
    }
    async void SendToClipboard() {
        if(sending || outgoing.Count==0) return;
        sending=true;
        string draft=outgoing.Dequeue();
        try {
            string translated=await Task.Run(()=>Translate(draft,"EN-US"));
            bool copied=false;
            for(int i=0;i<5 && !copied;i++) {
                try { Clipboard.SetText(translated); copied=true; }
                catch(System.Runtime.InteropServices.ExternalException) { }
                if(!copied) await Task.Delay(150);
            }
            if(!copied) ShowToast("Буфер занят. Черновик можно вернуть командой /ftdraft.");
            else {
                ShowToast("Перевод готов и скопирован.");
                if(toasts.Count>0) toasts[toasts.Count-1].Expires=DateTime.UtcNow.AddSeconds(3);
            }
        } catch { ShowToast("Ошибка DeepL. Черновик можно вернуть командой /ftdraft."); }
        finally { sending=false; }
    }
}
