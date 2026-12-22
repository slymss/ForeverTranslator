using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Translator {
    static class ClassTargets {
        static readonly Dictionary<string,string> Classes=Build();
        static Dictionary<string,string> Build() {
            var d=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            Add(d,"priest","прист|приста|присту|пристом|жрец|жреца");
            Add(d,"warlock","лок|лока|локу|локом|варлок|варлока|чернокнижник|чернокнижника");
            Add(d,"mage","маг|мага|магу|магом");
            Add(d,"warrior","вар|вара|вару|варом|воин|воина");
            Add(d,"rogue","рога|рогу|рогой|разбойник|разбойника");
            Add(d,"hunter","хант|ханта|ханту|хантом|охотник|охотника");
            Add(d,"druid","дру|друид|друида|друиду");
            Add(d,"paladin","пал|пала|палу|паладин|паладина");
            Add(d,"shaman","шам|шама|шаману|шаман|шамана");
            Add(d,"death knight","дк|дкшника|дкшник|рыцарь смерти|рыцаря смерти");
            Add(d,"monk","монах|монаха");
            Add(d,"demon hunter","дх|дхшника|дхшник|охотник на демонов|охотника на демонов");
            Add(d,"healer","хил|хила|хилу|хилом|хилера");
            Add(d,"tank","танк|танка|танку|танком");
            Add(d,"mob","моб|моба|мобу|мобом");
            Add(d,"boss","босс|босса|боссу|боссом");
            return d;
        }
        static void Add(Dictionary<string,string> d,string en,string aliases) {
            foreach(string alias in aliases.Split('|')) d[alias]=en;
        }
        static readonly Regex Sentence=new Regex(
            @"^\s*(?<i>я\s+)?(?<verb>шипну|шипни|шипай|шипаю|спулю|пульну|спуль|пуль|сагрю|сагри|законтролю|законтроль)\s+(?<target>[\p{L}]+(?:\s+[\p{L}]+)*)\s*[.!?]*\s*$",
            RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        internal static bool Translate(string text,string target,out string translated) {
            translated=null;
            if(!target.StartsWith("EN",StringComparison.OrdinalIgnoreCase)) return false;
            Match m=Sentence.Match(text);
            if(!m.Success) return false;
            string who;
            if(!Classes.TryGetValue(Regex.Replace(m.Groups["target"].Value.Trim(),@"\s+"," "),out who)) return false;
            string v=m.Groups["verb"].Value.ToLowerInvariant(), action;
            if(v.StartsWith("шип")) action="sheep";
            else if(v.StartsWith("сагр")) action="aggro";
            else if(v.StartsWith("законтрол")) action="crowd control";
            else action="pull";
            bool first=m.Groups["i"].Success || v.EndsWith("ну") || v.EndsWith("ю") || v=="шипаю";
            translated=(first?"I'll ":"")+action+" the "+who+".";
            if(!first) translated=Char.ToUpperInvariant(translated[0])+translated.Substring(1);
            return true;
        }
    }
}
