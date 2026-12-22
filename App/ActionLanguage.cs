using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Translator {
    static class ActionLanguage {
        static readonly Regex PairRu=new Regex(
            @"^\s*я\s+(?<a>шипну|шипаю|шиплю|спулю|пульну|пулю|сагрю|агрю)\s+(?<x>левого|правого)(?:\s+моба)?\s*[,;]?\s*(?:а\s+)?ты\s+(?<b>шипни|шипай|шипуй|спуль|пуль|сагри|агри)\s+(?<y>левого|правого)(?:\s+моба)?\s*[.!?]*\s*$",
            RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        static string Side(string s) { return s.StartsWith("лев",StringComparison.OrdinalIgnoreCase)?"left":"right"; }
        static string Verb(string s) {
            s=s.ToLowerInvariant();
            if(s.StartsWith("шип")) return "sheep";
            if(s.StartsWith("сагр") || s.StartsWith("агр")) return "aggro";
            return "pull";
        }
        internal static bool Translate(string text,string target,out string translated) {
            translated=null;
            if(!target.StartsWith("EN",StringComparison.OrdinalIgnoreCase)) return false;
            Match m=PairRu.Match(text);
            if(!m.Success) return false;
            string a=Verb(m.Groups["a"].Value), b=Verb(m.Groups["b"].Value);
            translated="I'll "+a+" the one on the "+Side(m.Groups["x"].Value)+
                ", and you "+b+" the one on the "+Side(m.Groups["y"].Value)+".";
            return true;
        }
        static readonly KeyValuePair<Regex,string>[] Hints={
            Hint(@"шип(?:ну|ни|аю|лю|ать|нуть|нул[аи]?|айте|уйте|уют|у|ом)?|пошип\p{L}*|шиповать",
                "Russian WoW шипнуть/шипать means to cast Polymorph (sheep a mob), not nudge"),
            Hint(@"(?:с|по)?пул(?:ь|ю|юс|ишь|ит|им|ят|ить|ил[аи]?|ьнул[аи]?|ьни|ьну|ьте|им|ься|иться)|спул\p{L}*|пулл\p{L}*|пулить|пулите",
                "Russian WoW пулить/спулить means pull an enemy into combat"),
            Hint(@"(?:с)?агр(?:ю|и|ит|ишь|им|ить|ил[аи]?|ите)|агрить|агронуть|агронул[аи]?",
                "Russian WoW агрить means aggro an enemy"),
            Hint(@"(?:за|кон)?трол(?:ь|ить|ю|ишь|ит|ил[аи]?|ьте)|контрол\p{L}*|законтрол\p{L}*",
                "Russian WoW контролить means crowd control"),
            Hint(@"(?:за|под)?хил(?:ь|ю|ить|ишь|ит|ил[аи]?|ьте)|хилить|хильте",
                "Russian WoW хилить means heal"),
            Hint(@"(?:с|про)?к[и]к(?:ни|ну|нуть|ать|ай|нул[аи]?|ните)|кикать|кикнуть",
                "Russian WoW кикнуть can mean interrupt a spell cast"),
            Hint(@"(?:с|рас|по)?рез(?:ни|ну|нуть|ать|ай|нул[аи]?|айте|ните)|ресни|реснуть",
                "Russian WoW реснуть means resurrect a player"),
            Hint(@"(?:за|по|пере)?баф(?:ни|ну|нуть|ать|ай|нул[аи]?|ните)|бафать|бафнуть",
                "Russian WoW бафнуть means apply a buff"),
            Hint(@"(?:с|за)?сап(?:ни|ну|нуть|ать|ай|нул[аи]?)|сапнуть|сапать",
                "Russian WoW сапнуть means use Sap"),
            Hint(@"(?:с|по|пере)?танк(?:уй|ую|ить|ишь|ит|ил[аи]?)|танч\p{L}*",
                "Russian WoW танчить means tank an enemy"),
            Hint(@"(?:за|по)?кайт(?:и|ю|ить|ишь|ит|ил[аи]?|ите)|кайтить",
                "Russian WoW кайтить means kite an enemy"),
            Hint(@"(?:за|по)?фир(?:ни|ну|нуть|ать|ай|нул[аи]?)|фирять|фирнуть",
                "Russian WoW фир means Fear"),
            Hint(@"(?:с|за)?стан(?:ни|ну|нуть|ить|ь|ул[аи]?)|станить",
                "Russian WoW станить means stun"),
            Hint(@"(?:с|за)?диспел(?:ь|ю|ить|ишь|ит|ил[аи]?|ьте)|диспелить",
                "Russian WoW диспелить means dispel an effect"),
            Hint(@"(?:с|по)?саммон(?:ь|ю|ить|ишь|ит|ил[аи]?|ьте)|саммонить",
                "Russian WoW саммонить means summon a player"),
            Hint(@"(?:за|про)?прок(?:нул[аи]?|нуть|ает|аетс[яь])|прокает",
                "Russian WoW прокнуть means a triggered effect procs"),
            Hint(@"(?:за|по)?вайп(?:ну|нулись|нуться|ать|нули|немся|аемся|нулись)|вайпнулись|вайпнемся",
                "Russian WoW вайпнуться means the group wipes"),
            Hint(@"(?:за|по)?респ(?:ни|ну|нуть|ить|ил[аи]?)|респавн\p{L}*",
                "Russian WoW респ means respawn"),
            Hint(@"(?:за|пере)?ролл(?:ь|ю|ить|ишь|ит|ил[аи]?)|роллить",
                "Russian WoW роллить means roll for loot"),
            Hint(@"(?:за|по|при)?инвайт(?:ни|ну|нуть|ить|ил[аи]?)|инвайтить",
                "Russian WoW инвайтить means invite to a group")
        };
        static KeyValuePair<Regex,string> Hint(string pattern,string value) {
            return new KeyValuePair<Regex,string>(new Regex(@"(?<![\p{L}\p{N}_])(?:"+pattern+@")(?![\p{L}\p{N}_])",
                RegexOptions.IgnoreCase|RegexOptions.CultureInvariant),value);
        }
        internal static void AddHints(string text,List<string> hints) {
            foreach(var hint in Hints) {
                if(hint.Key.IsMatch(text)) hints.Add(hint.Value);
                if(hints.Count>=6) break;
            }
        }
    }
}
