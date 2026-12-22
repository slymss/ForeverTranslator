using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Translator {
    // Local equivalents for complete short messages only.
    static readonly string[][] shortForms={
        new[]{"omw","уже в пути"}, new[]{"brt","скоро буду"},
        new[]{"gtg|g2g","мне пора"}, new[]{"lf tank","ищу танка"},
        new[]{"lf healer","ищу лекаря"}, new[]{"lf","ищу"},
        new[]{"kk|ok|okay","окей"}, new[]{"brb","скоро вернусь"},
        new[]{"afk","отошёл"}, new[]{"back|re","я вернулся"},
        new[]{"ty|thx|thanks|tyvm","спасибо"}, new[]{"yw","пожалуйста"},
        new[]{"np|no problem","без проблем"}, new[]{"sry|sorry","извини"},
        new[]{"pls|plz|please","пожалуйста"}, new[]{"nvm","неважно"},
        new[]{"idk","не знаю"}, new[]{"imo","по моему мнению"},
        new[]{"imho","по моему скромному мнению"}, new[]{"ikr","вот именно"},
        new[]{"lol","смешно"}, new[]{"lmao","очень смешно"},
        new[]{"wtf","что за фигня"}, new[]{"wb","с возвращением"},
        new[]{"gl","удачи"}, new[]{"hf","приятной игры"},
        new[]{"gl hf|glhf","удачи и приятной игры"}, new[]{"gg","хорошая игра"},
        new[]{"gg wp|ggwp","хорошая игра, отлично сыграно"},
        new[]{"oom","нет маны"}, new[]{"oom again","снова нет маны"},
        new[]{"lfm","ищем ещё игроков"}, new[]{"lfg","ищу группу"},
        new[]{"wtb","куплю"}, new[]{"wts","продам"}, new[]{"wtt","обменяю"},
        new[]{"pst","напиши в личку"}, new[]{"whisp","напиши в личку"},
        new[]{"gr","с возвращением"}, new[]{"gz|grats","поздравляю"},
        new[]{"mb","моя ошибка"}, new[]{"bg","поле боя"},
        new[]{"cd","кулдаун"}, new[]{"dps","урон в секунду"},
        new[]{"gg ez","легко выиграли"}, new[]{"gj","хорошая работа"},
        new[]{"gj all","все молодцы"}, new[]{"ty all","всем спасибо"},
         new[]{"afk sec","отошёл на секунду"},
        new[]{"inc","на нас идут"}, new[]{"incoming","на нас идут"},
        new[]{"grats|gz","поздравляю"}, new[]{"inv","пригласи"},
        new[]{"invite pls|inv pls","пригласи, пожалуйста"},
        new[]{"summ|summon pls","призови, пожалуйста"},
        new[]{"wait","подожди"}, new[]{"go","начинаем"},
        new[]{"kk go","окей, начинаем"}, new[]{"res pls|rez pls","воскреси, пожалуйста"},
        new[]{"спс|спасибо","Thanks"}, new[]{"пж|плиз|пожалуйста","Please"},
        new[]{"сорри|извини","Sorry"}, new[]{"нп|без проблем","No problem"},
        new[]{"имхо","In my humble opinion"}, new[]{"афк","AFK"},
        new[]{"брб","Be right back"}, new[]{"ок|окей|кк","Okay"},
        new[]{"го","Let's go"}, new[]{"хз","I don't know"},
        new[]{"вернулся","I'm back"}, new[]{"нет маны","I'm out of mana"}
    };
    static readonly Dictionary<string,string> shortToRu=BuildShort(false);
    static readonly Dictionary<string,string> shortToEn=BuildShort(true);
    static Dictionary<string,string> BuildShort(bool english) {
        var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(var pair in shortForms)
            foreach(string alias in pair[0].Split('|')) result[alias]=pair[1];
        if(english) {
            // Russian aliases can have several English equivalents.
            foreach(string k in new List<string>(result.Keys))
                if(!Regex.IsMatch(k,@"[А-Яа-яЁё]")) result.Remove(k);
            result["спс"]="Thanks"; result["спасибо"]="Thanks";
            result["пж"]="Please"; result["плиз"]="Please"; result["пожалуйста"]="Please";
            result["сорри"]="Sorry"; result["извини"]="Sorry"; result["нп"]="No problem";
            result["без проблем"]="No problem"; result["имхо"]="In my humble opinion";
            result["афк"]="AFK"; result["брб"]="BRB"; result["ок"]="Okay";
            result["окей"]="Okay"; result["кк"]="Okay"; result["го"]="Let's go";
            result["хз"]="I don't know"; result["вернулся"]="I'm back";
            result["нет маны"]="I'm out of mana";
        } else {
            foreach(string k in new List<string>(result.Keys))
                if(Regex.IsMatch(k,@"[А-Яа-яЁё]")) result.Remove(k);
            result["ok"]="окей"; result["okay"]="окей";
        }
        return result;
    }
    static bool TryShortTranslation(string text,string target,out string translated) {
        translated=null;
        if(SlangActions.Translate(text,target,out translated)) return true;
        if(SlangNouns.Translate(text,target,out translated)) return true;
        if(ClassTargets.Translate(text,target,out translated)) return true;
        if(ActionLanguage.Translate(text,target,out translated)) return true;
        if(PhraseData.Translate(text,target,out translated)) return true;
        if(TryLocationTranslation(text,target,out translated)) return true;
        var match=Regex.Match(text.Trim(),@"^([\p{L}\p{N}]+(?:\s+[\p{L}\p{N}]+)*)([.!?,…]*)$");
        if(!match.Success) return false;
        string key=Regex.Replace(match.Groups[1].Value,@"\s+"," ");
        if(target.StartsWith("RU",StringComparison.OrdinalIgnoreCase)) {
            var group=Regex.Match(key,@"^lf([1-9][0-9]?)m$",RegexOptions.IgnoreCase);
            if(group.Success) {
                translated="Ищем ещё игроков: "+group.Groups[1].Value+match.Groups[2].Value;
                return true;
            }
        }
        var map=target.StartsWith("EN",StringComparison.OrdinalIgnoreCase)?shortToEn:shortToRu;
        string value;
        if(!map.TryGetValue(key,out value)) return false;
        translated=value+match.Groups[2].Value;
        return true;
    }
    // Advisory context for full sentences, with original equivalents inspired by the WoW terminology index.
    static readonly string[][] wowTerms={
        new[]{"агро|агрить|aggro|threat","aggro / threat"},
        new[]{"вайп|вайпнуть|wipe","wipe"}, new[]{"кайт|кайтить|kite|kiting","kite / kiting"},
        new[]{"кулдаун|кд|cooldown","cooldown"}, new[]{"дебаф|debuff","debuff"},
        new[]{"баф|бафнуть|buff","buff"}, new[]{"диспел|диспелл|dispel","dispel"},
        new[]{"хил|хилить|healer|healing","healing / healer"}, new[]{"пул|пулить|pull","pull"},
        new[]{"дпс|dps","DPS"}, new[]{"гкд|gcd","global cooldown"},
        new[]{"лут|loot","loot"}, new[]{"бладласт|bloodlust","Bloodlust"},
        new[]{"бурст|burst","burst damage"}, new[]{"имба|overpowered","overpowered"},
        new[]{"афк|afk","AFK"}, new[]{"брб|brb","BRB"}, new[]{"имхо|imho","IMHO"},
        new[]{"инвиз|invis","invisibility"}, new[]{"рога|rogue","rogue"},
        new[]{"танк|tank","tank"}, new[]{"манареген|mana regen","mana regeneration"},
        new[]{"интеррапт|interrupt","interrupt"}, new[]{"кик|кикнуть|kick","interrupt / kick"},
        new[]{"стан|станить|stun","stun"}, new[]{"сайленс|silence","silence"},
        new[]{"овца|полиморф|polymorph|sheep","Polymorph"},
        new[]{"сап|sap","Sap"}, new[]{"фир|fear","Fear"}, new[]{"шд|shadowstep","Shadowstep"},
        new[]{"лук|bow","bow"}, new[]{"шмот|gear","gear"}, new[]{"гир|gear","gear"},
        new[]{"гирскор|гс|gear score|gearscore","gear score"}, new[]{"бис|bis","best in slot"},
        new[]{"рл|raid leader","raid leader"}, new[]{"рм|raid marker","raid marker"},
        new[]{"инвайт|инвайтить|invite","invite"}, new[]{"саммон|суммон|summon","summon"},
        new[]{"рез|резать|rez|resurrect","resurrect"}, new[]{"ребаф|rebuff","rebuff"},
        new[]{"фласк|flask","flask"}, new[]{"пот|потка|potion","potion"},
        new[]{"еда|food","food buff"}, new[]{"чарка|энчант|enchant","enchant"},
        new[]{"гем|gem","gem"}, new[]{"профа|profession","profession"},
        new[]{"хм|хардмод|hard mode","hard mode"}, new[]{"героик|heroic","heroic difficulty"},
        new[]{"нормал|normal","normal difficulty"}, new[]{"инст|instance","instance"},
        new[]{"данж|dungeon","dungeon"}, new[]{"рейд|raid","raid"},
        new[]{"босс|boss","boss"}, new[]{"треш|trash","trash mobs"},
        new[]{"моб|mob","mob"}, new[]{"патруль|patrol","patrol"},
        new[]{"респ|respawn","respawn"}, new[]{"репа|reputation","reputation"},
        new[]{"квест|quest","quest"}, new[]{"дейлик|daily","daily quest"},
        new[]{"бг|bg","battleground"}, new[]{"пвп|pvp","PvP"},
        new[]{"пве|pve","PvE"}, new[]{"арена|arena","arena"},
        new[]{"реси|resilience","resilience"}, new[]{"шд|shadow dance","Shadow Dance"},
        new[]{"бабл|bubble","bubble"}, new[]{"боп|bop","Blessing of Protection"},
        new[]{"бл|bl","Bloodlust"}, new[]{"хаст|haste","haste"},
        new[]{"крит|crit","critical strike"}, new[]{"арп|arp","armor penetration"},
        new[]{"меткость|hit rating","hit rating"}, new[]{"прок|proc","proc"},
        new[]{"дот|dot","damage over time"}, new[]{"хот|hot","healing over time"},
        new[]{"аое|aoe","area of effect"}, new[]{"сс|cc","crowd control"},
        new[]{"тп|tp","teleport"}, new[]{"хс|hearthstone","Hearthstone"},
        new[]{"ваншот|oneshot","one-shot"}, new[]{"макрос|macro","macro"},
        new[]{"патч|patch","patch"}, new[]{"таланты|talents","talents"},
        new[]{"спек|spec","specialization"}, new[]{"респек|respec","respec"},
        new[]{"гильдия|guild","guild"}, new[]{"пати|party","party"},
        new[]{"лфг|lfg","looking for group"}, new[]{"лфм|lfm","looking for more"},
        new[]{"мейн|main","main character"}, new[]{"альт|alt","alternate character"}
    };
    static readonly List<KeyValuePair<Regex,string>> termPatterns=BuildPatterns();
    static List<KeyValuePair<Regex,string>> BuildPatterns() {
        var list=new List<KeyValuePair<Regex,string>>();
        AddLocationPatterns(list);
        var terms=new List<string[]>(wowTerms);
        terms.AddRange(ExtraTerms());
        foreach(var term in terms) {
            string[] aliases=term[0].Split('|');
            for(int i=0;i<aliases.Length;i++) aliases[i]=Regex.Escape(aliases[i]);
            var re=new Regex(@"(?<![\p{L}\p{N}_])(?:"+String.Join("|",aliases)+@")(?![\p{L}\p{N}_])",
                RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
            list.Add(new KeyValuePair<Regex,string>(re,term[0].Split('|')[0]+" = "+term[1]));
        }
        return list;
    }
    string GlossaryContext(string text) {
        if(!(preferences.Glossary ?? true)) return "";
        var hints=new List<string>();
        SlangActions.AddHints(text,hints);
        ActionLanguage.AddHints(text,hints);
        foreach(string hint in PhraseData.Context(text)) if(hints.Count<6) hints.Add(hint);
        foreach(var term in termPatterns) {
            if(term.Key.IsMatch(text)) hints.Add(term.Value);
            if(hints.Count>=8) break;
        }
        return hints.Count==0 ? "" : "World of Warcraft game chat. Terminology: "+String.Join("; ",hints.ToArray());
    }
}
