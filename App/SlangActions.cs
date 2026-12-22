using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Translator {
    static class SlangActions {
        // English verb, imperative forms, future first person, infinitive.
        const string Rows=@"dispel~диспельни|диспели|диспелль|диспель|диспелни|диспельте|диспелите~диспельну|диспелну~диспелить|диспеллить|диспельнуть
cleanse~клинсь|клинсни|клинсани|клинсите|клинс~клинсну~клинсить|клинснуть
purge~пуржни|пурж|пуржуйте~пуржну~пуржить|пуржнуть
remove the curse~декурсь|декурсни|декурсьте~декурсну~декурсить|декурснуть
heal~хиль|хильни|хильте|хильните|похиль|похилите~хильну|похилю~хилить|хильнуть
resurrect~ресни|резни|реснись|ресай|ресните|резните~ресну|резну~реснуть|резнуть|ресить
summon~саммонь|саммоньни|саммоньте|саммони|призови~саммонну~саммонить|саммоннуть
sheep~шипни|шипай|шипуй|шипьте|шипните~шипну~шипать|шипнуть|шиповать
pull~спуль|пуль|пульни|спулите|пульте|пульните~спулю|пульну~пулить|спулить|пуллить|пульнуть
aggro~сагри|агри|сагрите|агрите~сагрю|агрю~агрить|сагрить
taunt~таунтни|таунть|таунтите~таунтну~таунтить|таунтнуть
interrupt~кикни|кикай|кикайте|сбей|сбейте|сбивай|сбивайте|интерраптни~кикну|собью~кикнуть|кикать|интерраптить
stun~стань|станни|станьте|станьте~станну~станить|станнуть
fear~фирни|фирь|фирьте~фирну~фирнуть|фирять
sap~сапни|сапай|сапайте~сапну~сапнуть|сапать
root~рутни|рути~рутну~рутить|рутнуть
snare~замедли|замедляй|снэрни~замедлю~замедлить|снэрить
silence~сайленьсни|сайленсьни|сало дай~сайленсну~сайленсить
freeze~заморозь|фризни|фризь~заморожу|фризню~заморозить|фризнить
crowd control~законтроль|контроль|законтрольте|контрольте~законтролю~контролить|законтролить
kite~кайть|кайти|кайтите~кайтну~кайтить|кайтнуть
buff~бафни|бафай|бафьте|бафните~бафну~бафнуть|бафать|бафить
rebuff~ребафни|ребафай|ребафните~ребафну~ребафнуть|ребафать
debuff~дебафни|дебафай|дебафните~дебафну~дебафнуть|дебафать
disarm~дизарми|дизармни~дизармну~дизармить|дизармнуть
spellsteal~спеллстилни|спеллстиль~спеллстилну~спеллстилить
reflect~рефлектни|рефлекти~рефлектну~рефлектить
counterspell~каунтерспелль|ксни~ксну~ксить
heal over time~хотни|хотай~хотну~хотнуть|хотать
shield~прикрой щитом|шилдни~шилдну~шилдить
resurrect~воскреси|воскрешай~воскрешу~воскресить|воскрешать
focus~фокусь|фокуси|фокусите~фокусну~фокусить
switch targets~свитчни|свитчь|свитчите~свитчну~свитчить|свитчнуть
finish off~добей|добивай|добейте~добью~добить
attack~бей|бейте|атакуй~ударю~бить|атаковать
run away~отбегай|отбегайте~отбегу~отбежать|отбегать
move in~подойди|подбеги|подойдите~подойду~подойти
stack~стакнись|стакайтесь|стакуйтесь~стакнусь~стакаться|стакнуться
spread out~разойдитесь|расходитесь|спредьтесь~разойдусь~разойтись|спредиться
soak~сокни|сокайте~сокну~сокать
kick~кикни из группы~кикну~кикнуть из группы
invite~инвайтни|инвайть|пригласи|инвайтните~инвайтну|приглашу~инвайтить|пригласить
whisper~шепни|висперни|висперь~висперну|шепну~висперить|шепнуть
trade~трейдни|трейдь~трейдну~трейдить
roll~ролль|рольни|ролльте~ролльну~роллить|рольнуть
drink~попей|пейте~попью~пить
eat~поешь|ешьте~поем~поесть
mount up~садись на маунта|маунтись~маунтнусь~маунтиться
dispel~диспеллни~диспеллну~диспеллить
remove the debuff~сними дебаф|снимите дебаф~сниму дебаф~снять дебаф
use a potion~потни|потай~потну~потать
reset the boss~ресетни|ресеть~ресетну~ресетить
loot~лутай|лутни|лутайте~лутну~лутать|лутить
enchant~энчантни|энчантай~энчантну~энчантить
craft~крафтань|крафти|крафть~крафтану~крафтить|крафтануть
teleport~тпшни|телепортни~тпшну~тпшнуть|телепортировать
portal~портни|портани~портну~портнуть|портануть";
        class Entry {
            public string English;
            public int Kind;
        }
        static readonly Dictionary<string,Entry> Words=Build();
        static Dictionary<string,Entry> Build() {
            var d=new Dictionary<string,Entry>(StringComparer.OrdinalIgnoreCase);
            foreach(string line in Rows.Split('\n')) {
                string[] fields=line.Trim().Split('~');
                if(fields.Length!=4) continue;
                for(int i=1;i<=3;i++) foreach(string word in fields[i].Split('|')) {
                    if(!d.ContainsKey(word)) d.Add(word,new Entry {English=fields[0],Kind=i});
                }
            }
            return d;
        }
        static readonly Dictionary<string,string> Targets=BuildTargets();
        static Dictionary<string,string> BuildTargets() {
            var d=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            Add(d,"me","меня|мне|на мне|с меня");
            Add(d,"him","его|него|на него");
            Add(d,"her","её|ее|неё|нее");
            Add(d,"them","их|них");
            Add(d,"the target","цель|цели|цел|таргет|таргета");
            Add(d,"the priest","прист|приста|присту|жрец|жреца");
            Add(d,"the warlock","лок|лока|локу|варлок|варлока|чернокнижника");
            Add(d,"the mage","маг|мага|магу");
            Add(d,"the warrior","вар|вара|воин|воина");
            Add(d,"the rogue","рога|рогу|разбойника");
            Add(d,"the hunter","хант|ханта|охотника");
            Add(d,"the druid","дру|друида|друид");
            Add(d,"the paladin","пал|пала|паладина");
            Add(d,"the shaman","шама|шаман|шамана");
            Add(d,"the death knight","дк|дкшника|рыцаря смерти");
            Add(d,"the monk","монаха|монах");
            Add(d,"the demon hunter","дх|дхшника|охотника на демонов");
            Add(d,"the tank","танка|танк");
            Add(d,"the healer","хила|хил|хилера");
            Add(d,"the mob","моба|моб");
            Add(d,"the boss","босса|босс");
            Add(d,"the add","адда|адд");
            Add(d,"the one on the left","левого|левого моба");
            Add(d,"the one on the right","правого|правого моба");
            Add(d,"the debuff","дебаф|дебафф");
            Add(d,"the curse","проклятие");
            Add(d,"the poison","яд");
            return d;
        }
        static void Add(Dictionary<string,string> d,string en,string words) {
            foreach(string w in words.Split('|')) d[w.Replace('ё','е')]=en;
        }
        static string Normalize(string s) {
            return Regex.Replace(s.ToLowerInvariant().Replace('ё','е'),@"\s+"," ").Trim();
        }
        internal static bool Translate(string text,string target,out string translated) {
            translated=null;
            if(!target.StartsWith("EN",StringComparison.OrdinalIgnoreCase)) return false;
            Match m=Regex.Match(text.Trim(),@"^(?<i>я\s+)?(?<v>[\p{L}]+)(?:\s+(?<obj>[\p{L}]+(?:\s+[\p{L}]+)*))?(?<p>[.!?…]*)$",
                RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
            if(!m.Success) return false;
            Entry e;
            if(!Words.TryGetValue(Normalize(m.Groups["v"].Value),out e)) return false;
            bool first=m.Groups["i"].Success || e.Kind==2;
            if(m.Groups["i"].Success && e.Kind!=2) return false;
            string obj=Normalize(m.Groups["obj"].Value), to="";
            if(obj.Length>0 && !Targets.TryGetValue(obj,out to)) return false;
            string verb=e.English;
            if(obj.Length==0 && !first && e.Kind==1 && verb=="dispel") to="it";
            if(obj=="меня" && (verb=="pull" || verb=="aggro" || verb=="taunt")) to="it off me";
            if(obj=="с меня" && verb=="dispel") to="it from me";
            string result=(first?"I'll ":"")+verb+(to.Length>0?" "+to:"");
            if(!first) result=Char.ToUpperInvariant(result[0])+result.Substring(1);
            string punctuation=m.Groups["p"].Value;
            translated=result+(punctuation.Length>0?punctuation:".");
            return true;
        }
        static readonly Regex Token=new Regex(@"[\p{L}]+",RegexOptions.CultureInvariant);
        internal static void AddHints(string text,List<string> hints) {
            var seen=new HashSet<string>();
            foreach(Match m in Token.Matches(text)) {
                Entry e;
                if(Words.TryGetValue(Normalize(m.Value),out e) && seen.Add(e.English))
                    hints.Add(m.Value+" = "+e.English+" (WoW action)");
                if(seen.Count>=4) break;
            }
        }
    }
}
