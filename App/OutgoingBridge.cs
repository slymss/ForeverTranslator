using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Translator {
    readonly Queue<string> outgoing=new Queue<string>();
    bool sending;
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
        } catch { ShowToast("Ошибка DeepL. Черновик можно вернуть командой /ftdraft."); }
        finally { sending=false; }
    }
}
